using System;
using System.Collections.Generic;
using System.Linq;
using GBX.NET;
using GBX.NET.Engines.MwFoundations;
using GBX.NET.Engines.Plug;
using GBX.NET.Serialization.Chunking;
using Tman.Core.Catalog;
using Tman.Core.Game;
using Tman.Paks;

namespace Tman.Core.Surfaces.Building
{
    /// <summary>
    /// Merges prefab geometry into one static object and dresses its deck slots for a surface.
    /// </summary>
    internal sealed class SurfaceBlockMesh(PartGeometry geometry, GameMaterials gameMaterials)
    {
        private const string PlaceholderMaterial = @"Stadium\Media\Material\TechnicsTrims";

        private const string SeeThroughMaterial = @"Stadium\Media\Material_BlockCustom\CustomGlass";

        private const int NearestLod = 1;

        // Without a deck family, only collision-backed parts of an item take the surface.
        public CPlugStaticObjectModel Merge(IReadOnlyList<PrefabParts.Part> parts, DeckFamily? family, Block block, Surface surface, SurfaceTarget target, MaterialDressing dressing)
        {
            var texture = target.Texture(block);
            var collidable = parts.First(part => geometry.CollisionMesh(part) is not null);
            var model = new CPlugStaticObjectModel
            {
                Version = collidable.Model.Version,
                IsMeshCollidable = collidable.Model.IsMeshCollidable
            };
            model.Mesh = geometry.Solid(collidable).CloneWithVisuals();
            model.Shape = CopySurface(geometry.Shape(collidable)!);
            var solid = model.Mesh;
            var shape = model.Shape;
            var source = (CPlugSurface.Mesh)shape.Surf!;
            var mesh = new CPlugSurface.Mesh { Version = source.Version, OctreeVersion = source.OctreeVersion, GameplayMainDir = source.GameplayMainDir };
            shape.Surf = mesh;
            var visuals = new List<CPlugVisual3D>();
            var islands = new List<IReadOnlyList<CPlugVisual3D>>();
            var geoms = new List<CPlugSolid2Model.ShadedGeom>();
            var merged = new MergedMaterials();
            var vertices = new List<Vec3>();
            var triangles = new List<CPlugSurface.Mesh.Triangle>();
            var modelerLookVisuals = new HashSet<int>();
            var lodDistances = LodLevels.Merge(parts.Select(part => geometry.Solid(part).LodMaxDistAtFov90 ?? []));

            foreach (var part in parts)
            {
                var partSolid = geometry.Solid(part);
                var partShape = geometry.Shape(part);
                var links = geometry.MaterialLinks(part, partSolid, partShape);
                var mapping = MapSlots(links, target, texture, family, block, surface, dressing, geometry.CollisionMesh(part) is not null, merged);
                var visualBase = visuals.Count;
                var partVisuals = new List<CPlugVisual3D>();
                foreach (var visual in partSolid.Visuals ?? [])
                {
                    var copy = VisualTransform.Copy((CPlugVisual3D)visual, part.Position, part.Rotation);
                    visuals.Add(copy);
                    partVisuals.Add(copy);
                }
                islands.Add(partVisuals);
                foreach (var geom in partSolid.ShadedGeoms ?? [])
                {
                    var lodMask = LodLevels.Remap(geom.LodMask, partSolid.LodMaxDistAtFov90 ?? [], lodDistances);
                    if (lodMask == 0)
                    {
                        // Only seen beyond the farthest distance that was kept.
                        continue;
                    }
                    if (mapping.ModelerLook[geom.MaterialIndex])
                    {
                        modelerLookVisuals.Add(geom.VisualIndex + visualBase);
                    }
                    geoms.Add(new CPlugSolid2Model.ShadedGeom
                    {
                        VisualIndex = geom.VisualIndex + visualBase,
                        MaterialIndex = mapping.Materials[geom.MaterialIndex],
                        U01 = geom.U01,
                        LodMask = lodMask,
                        U02 = geom.U02
                    });
                    if (mapping.Overlays[geom.MaterialIndex] is { } overlayIndex)
                    {
                        var decal = DecalCopy(partVisuals[geom.VisualIndex]);
                        visuals.Add(decal);
                        partVisuals.Add(decal);
                        geoms.Add(new CPlugSolid2Model.ShadedGeom
                        {
                            VisualIndex = visuals.Count - 1,
                            MaterialIndex = overlayIndex,
                            U01 = geom.U01,
                            LodMask = lodMask,
                            U02 = geom.U02
                        });
                    }
                }
                if (geometry.CollisionMesh(part) is not { } partMesh)
                {
                    continue;
                }
                var slots = ShapeSlots(part, partShape!, family, target, dressing);
                var vertexBase = vertices.Count;
                vertices.AddRange(partMesh.Vertices!.Select(vertex => Transforms.Rotate(part.Rotation, vertex) + part.Position));
                foreach (var triangle in partMesh.Triangles!)
                {
                    var slot = slots[triangle.SurfaceIndex];
                    triangles.Add(new CPlugSurface.Mesh.Triangle
                    {
                        Indices = triangle.Indices + new Int3(vertexBase, vertexBase, vertexBase),
                        U02 = slot.Deck ? (byte)target.Physics : triangle.U02,
                        U03 = slot.Gameplay is { } gameplay ? (byte)gameplay : triangle.U03
                    });
                }
            }
            if (target.Look is { } look && modelerLookVisuals.Count > 0)
            {
                ModelerUvs.Project(modelerLookVisuals.Select(index => visuals[index]), visuals, look);
            }
            Finish(solid, parts, visuals, islands, geoms, merged, lodDistances, vertices);
            if (target.Look is not null)
            {
                // Prevent per-block baked-light variation on the modeler material.
                solid.PreLightGenerator = null;
            }
            mesh.Vertices = [.. vertices];
            SetSurfaces(shape, triangles);
            mesh.Triangles = [.. triangles];
            if (family is null)
            {
                BodyOnly(solid);
                BodyOnly(shape);
            }
            return model;
        }

        public CPlugStaticObjectModel SeeThrough(CPlugStaticObjectModel model, IReadOnlyList<PrefabParts.Part> parts)
        {
            if (parts.FirstOrDefault(part => geometry.Solid(part).ShadedGeoms is { Length: > 0 }) is not { } shown)
            {
                return model;
            }
            var solid = BodyOnly(geometry.Solid(shown).CloneWithVisuals());
            var merged = new MergedMaterials();
            var glass = merged.IndexOf(SeeThroughMaterial, CPlugSurface.MaterialId.NotCollidable, CPlugSurface.GameplayId.None);
            var visuals = new List<CPlugVisual3D>();
            var islands = new List<IReadOnlyList<CPlugVisual3D>>();
            var geoms = new List<CPlugSolid2Model.ShadedGeom>();
            foreach (var part in parts)
            {
                var partSolid = geometry.Solid(part);
                var kept = (partSolid.ShadedGeoms ?? []).Where(geom => (geom.LodMask & NearestLod) != 0 && Textured((CPlugVisual3D)partSolid.Visuals![geom.VisualIndex])).ToList();
                var used = kept.Select(geom => geom.VisualIndex).Distinct().Order().ToList();
                var visualIndex = used.Select((source, index) => (source, index)).ToDictionary(pair => pair.source, pair => visuals.Count + pair.index);
                var partVisuals = used.Select(index => VisualTransform.Copy((CPlugVisual3D)partSolid.Visuals![index], part.Position, part.Rotation)).ToList();
                visuals.AddRange(partVisuals);
                islands.Add(partVisuals);
                geoms.AddRange(kept.Select(geom => new CPlugSolid2Model.ShadedGeom
                {
                    VisualIndex = visualIndex[geom.VisualIndex],
                    MaterialIndex = glass,
                    U01 = geom.U01,
                    LodMask = NearestLod,
                    U02 = geom.U02
                }));
            }
            if (geoms.Count == 0)
            {
                return model;
            }
            solid.PreLightGenerator = null;
            foreach (var stream in visuals.Select(visual => visual.VertexStreams![0]))
            {
                var set = stream.UVs!.Keys.Max();
                stream.UVs[set] = new Vec2[stream.UVs[set].Length];
            }
            Finish(solid, parts, visuals, islands, geoms, merged, [], model.Shape?.Surf is CPlugSurface.Mesh shape ? shape.Vertices ?? [] : []);
            model.Mesh = solid;
            return model;
        }

        private SlotMapping MapSlots(
            string[] links,
            SurfaceTarget target,
            string texture,
            DeckFamily? family,
            Block block,
            Surface surface,
            MaterialDressing dressing,
            bool hasCollision,
            MergedMaterials merged)
        {
            var materials = new int[links.Length];
            var overlays = new int?[links.Length];
            var modelerLook = new bool[links.Length];
            for (var slot = 0; slot < links.Length; slot++)
            {
                var original = links[slot];
                var gameplayCollision = GameMaterials.IsGameplayCollision(original);
                var deck = family is { } deckFamily
                    ? deckFamily.IsDeck(original)
                    : hasCollision
                        ? SurfaceRules.ShouldSurfaceItem(true, gameplayCollision, Drivable(original, dressing))
                        : SurfaceRules.ShouldSurfaceVisualOnlyMaterial(block, surface, original);
                var overlay = family?.DeckOverlay(original);
                var border = DeckFamily.IsOpenBorder(original);
                var surfaced = deck || overlay is not null;
                var link = surfaced ? texture : border ? OpenBorder(texture) : dressing.Dress(original);
                var (physics, gameplay) = gameplayCollision
                    ? (target.Physics, dressing.StripGameplay(original))
                    : gameMaterials.SurfaceOf(link);
                var textureBorder = border && string.Equals(link, texture, StringComparison.OrdinalIgnoreCase);
                if (surfaced)
                {
                    materials[slot] = merged.IndexOf(link, target.Physics, gameplay, target.Look);
                }
                else if (border)
                {
                    materials[slot] = merged.IndexOf(link, target.Physics, gameplay, textureBorder ? target.Look : null);
                }
                else
                {
                    materials[slot] = merged.IndexOf(link, physics, gameplay);
                }
                modelerLook[slot] = target.Look is not null && (surfaced || textureBorder);
                if (overlay is not null && dressing.OverlayTwin(overlay) is { } twin)
                {
                    overlays[slot] = merged.IndexOf(twin, CPlugSurface.MaterialId.NotCollidable, CPlugSurface.GameplayId.None);
                }
            }
            return new SlotMapping(materials, overlays, modelerLook);
        }

        /// <summary>
        /// Material and overlay indices plus modeler-look flags for every material slot of one part.
        /// </summary>
        private sealed record SlotMapping(int[] Materials, int?[] Overlays, bool[] ModelerLook);

        private bool Drivable(string link, MaterialDressing dressing) =>
            !GameMaterials.IsGameplayCollision(link)
            && !PakPath.Name(link).StartsWith("Decal", StringComparison.Ordinal)
            && gameMaterials.PhysicsOf(dressing.Dress(link)) != CPlugSurface.MaterialId.NotCollidable;

        private static bool Textured(CPlugVisual3D visual) => visual.VertexStreams?.FirstOrDefault()?.UVs is { Count: > 0 };

        private void Finish(CPlugSolid2Model solid, IReadOnlyList<PrefabParts.Part> parts, List<CPlugVisual3D> visuals, List<IReadOnlyList<CPlugVisual3D>> islands, List<CPlugSolid2Model.ShadedGeom> geoms, MergedMaterials merged, float[] lodDistances, IEnumerable<Vec3> collision)
        {
            solid.LodMaxDistAtFov90 = lodDistances;
            if (LightmapAtlas.Repack(islands) is { } layout && solid.PreLightGenerator is { } lightmap)
            {
                solid.PreLightGenerator = PreLight(lightmap, parts.Max(part => geometry.Solid(part).PreLightGenerator?.U02 ?? 0), layout);
            }
            solid.Visuals = [.. visuals];
            solid.ShadedGeoms = [.. geoms];
            solid.CustomMaterials = merged.ToArray();
            solid.Materials = null;
            solid.MaterialIds = [];
            solid.MaterialInsts = null;
            solid.Lights = [];
            solid.LightUserModels = [];
            solid.LightInsts = [];
            solid.FileWriteTime = null;
            solid.Boxes = [VisualTransform.Bounds(collision.Concat(visuals.SelectMany(visual => visual.VertexStreams![0].Positions!)))];
        }

        public CPlugStaticObjectModel? Collision(IReadOnlyList<PrefabParts.Part> parts, MaterialDressing? dressing)
        {
            if (parts.FirstOrDefault(part => geometry.Solid(part).ShadedGeoms is { Length: > 0 }) is not { } shown)
            {
                return null;
            }
            var collidable = parts.FirstOrDefault(part => geometry.CollisionMesh(part) is not null);
            var sourceModel = (collidable ?? parts[0]).Model;
            var model = new CPlugStaticObjectModel
            {
                Version = sourceModel.Version,
                IsMeshCollidable = sourceModel.IsMeshCollidable
            };
            model.Mesh = BodyOnly(geometry.Solid(collidable ?? parts[0]).CloneWithVisuals());
            model.Shape = collidable is null ? null : BodyOnly(CopySurface(geometry.Shape(collidable)!));
            var vertices = new List<Vec3>();
            var triangles = new List<CPlugSurface.Mesh.Triangle>();
            foreach (var part in parts)
            {
                if (geometry.CollisionMesh(part) is not { } partMesh)
                {
                    continue;
                }
                var slots = dressing is null ? null : DressedSlots(part, geometry.Shape(part)!, dressing);
                var vertexBase = vertices.Count;
                vertices.AddRange(partMesh.Vertices!.Select(vertex => Transforms.Rotate(part.Rotation, vertex) + part.Position));
                triangles.AddRange(partMesh.Triangles!.Select(triangle => new CPlugSurface.Mesh.Triangle
                {
                    Indices = triangle.Indices + new Int3(vertexBase, vertexBase, vertexBase),
                    U02 = slots?.ElementAtOrDefault(triangle.SurfaceIndex)?.Physics is { } physics ? (byte)physics : triangle.U02,
                    U03 = slots?.ElementAtOrDefault(triangle.SurfaceIndex)?.Gameplay is { } gameplay ? (byte)gameplay : triangle.U03
                }));
            }
            if (model.Shape is { Surf: CPlugSurface.Mesh source })
            {
                SetSurfaces(model.Shape, triangles);
                model.Shape.Surf = new CPlugSurface.Mesh { Version = source.Version, OctreeVersion = source.OctreeVersion, GameplayMainDir = source.GameplayMainDir, Vertices = [.. vertices], Triangles = [.. triangles] };
            }
            Hide(model.Mesh, geometry.Solid(shown), shown.Position, shown.Rotation, vertices);
            return model;
        }

        public CPlugSolid2Model InvisibleSolid(CPlugSolid2Model source, IReadOnlyList<Vec3> extent)
        {
            var solid = BodyOnly(source.CloneWithVisuals());
            Hide(solid, source, Vec3.Zero, Quat.Identity, extent);
            return solid;
        }

        private static void Hide(CPlugSolid2Model solid, CPlugSolid2Model source, Vec3 position, Quat rotation, IReadOnlyList<Vec3> extent)
        {
            var (placeholder, geom, material) = Placeholder(source, position, rotation, extent);
            solid.Visuals = [placeholder];
            solid.ShadedGeoms = [geom];
            solid.CustomMaterials = [material];
            solid.Materials = null;
            solid.MaterialIds = [];
            solid.MaterialInsts = null;
            solid.Lights = [];
            solid.LightUserModels = [];
            solid.LightInsts = [];
            solid.PreLightGenerator = null;
            solid.FileWriteTime = null;
            solid.Boxes = extent.Count == 0 ? solid.Boxes : [VisualTransform.Bounds(extent)];
        }

        private static (CPlugVisual3D Visual, CPlugSolid2Model.ShadedGeom Geom, CPlugSolid2Model.Material Material) Placeholder(CPlugSolid2Model source, Vec3 position, Quat rotation, IReadOnlyList<Vec3> collision)
        {
            var geom = source.ShadedGeoms![0];
            var visual = VisualTransform.Copy((CPlugVisual3D)source.Visuals![geom.VisualIndex], position, rotation);
            IReadOnlyList<Vec3> extent = collision.Count > 0 ? collision : visual.VertexStreams![0].Positions!;
            var min = new Vec3(extent.Min(point => point.X), extent.Min(point => point.Y), extent.Min(point => point.Z));
            var max = new Vec3(extent.Max(point => point.X), extent.Max(point => point.Y), extent.Max(point => point.Z));
            foreach (var stream in visual.VertexStreams ?? [])
            {
                stream.Positions = [.. stream.Positions!.Select((_, index) => index == 1 ? max : min)];
            }
            if (visual is CPlugVisualIndexed { IndexBuffer: { Indices: { } indices } buffer } indexed)
            {
                var hidden = (CPlugIndexBuffer)buffer.DeepClone();
                hidden.Indices = new int[indices.Length];
                indexed.IndexBuffer = hidden;
            }
            visual.BoundingBox = VisualTransform.Bounds(extent);
            var merged = new MergedMaterials();
            merged.IndexOf(PlaceholderMaterial, CPlugSurface.MaterialId.NotCollidable, CPlugSurface.GameplayId.None);
            return (visual, new CPlugSolid2Model.ShadedGeom { VisualIndex = 0, MaterialIndex = 0, U01 = geom.U01, LodMask = geom.LodMask, U02 = geom.U02 }, merged.ToArray()[0]);
        }

        private static T BodyOnly<T>(T node) where T : CMwNod
        {
            foreach (var chunk in node.Chunks.OfType<IHeaderChunk>().ToList())
            {
                node.Chunks.Remove(chunk);
            }
            return node;
        }

        // A triangle's SurfaceIndex points into the shape's list of surface ids. The list copied from one part does
        // not cover the merged triangles, so it is rebuilt from the physics and gameplay each triangle carries.
        private static void SetSurfaces(CPlugSurface shape, List<CPlugSurface.Mesh.Triangle> triangles)
        {
            var ids = new List<ushort>();
            for (var i = 0; i < triangles.Count; i++)
            {
                var id = (ushort)(triangles[i].U02 | (triangles[i].U03 << 8));
                var index = ids.IndexOf(id);
                if (index < 0)
                {
                    index = ids.Count;
                    ids.Add(id);
                }
                triangles[i] = triangles[i] with { SurfaceIndex = (short)index };
            }
            shape.Materials = [];
            foreach (var chunk in shape.Chunks.OfType<CPlugSurface.Chunk0900C003>())
            {
                chunk.U04 = [.. ids];
            }
        }

        private static CPlugSurface CopySurface(CPlugSurface source)
        {
            var copy = new CPlugSurface
            {
                Surf = source.Surf,
                SurfVersion = source.SurfVersion,
                Materials = [.. source.Materials]
            };
            copy.References.Geom.CopyFrom(source.References.Geom);
            copy.References.Skel.CopyFrom(source.References.Skel);
            foreach (var chunk in source.Chunks)
            {
                copy.Chunks.Add(chunk.DeepClone());
            }
            return copy;
        }

        public CPlugSurface InlineSurface(CPlugSurface surface, Gbx owner, string ownerPath, MaterialDressing dressing, CPlugMaterial template)
        {
            var copy = BodyOnly(CopySurface(surface));
            var slots = (surface.Materials ?? []).Select(material => material.References.Material.File is { } file ? Slot(gameMaterials.Link(ownerPath, owner, file.FilePath), dressing) : new DressedSlot(null, null)).ToArray();
            if (copy.Surf is not CPlugSurface.Mesh source)
            {
                copy.Materials = [.. (surface.Materials ?? []).Select((material, index) =>
                {
                    var (physics, gameplay) = material.References.Material.File is { } file ? gameMaterials.SurfaceOf(gameMaterials.Link(ownerPath, owner, file.FilePath)) : (material.Material?.SurfaceId ?? material.SurfaceId ?? CPlugSurface.MaterialId.Concrete, material.Material?.GameplayId ?? CPlugSurface.GameplayId.None);
                    var inline = (CPlugMaterial)template.DeepClone();
                    inline.SurfaceId = slots[index].Physics ?? physics;
                    inline.GameplayId = slots[index].Gameplay ?? gameplay;
                    return new CPlugSurface.SurfMaterial { Material = inline };
                })];
                return copy;
            }
            var surfaces = source.Triangles!.Select(triangle => (
                Triangle: triangle,
                Physics: slots.ElementAtOrDefault(triangle.SurfaceIndex)?.Physics is { } physics ? (byte)physics : triangle.U02,
                Gameplay: slots.ElementAtOrDefault(triangle.SurfaceIndex)?.Gameplay is { } gameplay ? (byte)gameplay : triangle.U03)).ToList();
            var kinds = surfaces.Select(surface => (surface.Physics, surface.Gameplay)).Distinct().ToList();
            copy.Surf = new CPlugSurface.Mesh
            {
                Version = source.Version,
                OctreeVersion = source.OctreeVersion,
                GameplayMainDir = source.GameplayMainDir,
                Vertices = source.Vertices,
                Triangles = [.. surfaces.Select(surface => new CPlugSurface.Mesh.Triangle
                {
                    Indices = surface.Triangle.Indices,
                    SurfaceIndex = (short)kinds.IndexOf((surface.Physics, surface.Gameplay)),
                    U02 = surface.Physics,
                    U03 = surface.Gameplay
                })]
            };
            copy.Materials = [.. kinds.Select(kind =>
            {
                var material = (CPlugMaterial)template.DeepClone();
                material.SurfaceId = (CPlugSurface.MaterialId)kind.Physics;
                material.GameplayId = (CPlugSurface.GameplayId)kind.Gameplay;
                return new CPlugSurface.SurfMaterial { Material = material };
            })];
            return copy;
        }

        public CPlugSurface TriggerShape(CPlugSurface surface, Gbx owner, string ownerPath)
        {
            var copy = CopySurface(surface);
            copy.Materials = [.. (surface.Materials ?? []).Select(material => new CPlugSurface.SurfMaterial
            {
                SurfaceId = material.References.Material.File is { } file
                    ? gameMaterials.PhysicsOf(gameMaterials.Link(ownerPath, owner, file.FilePath))
                    : material.Material?.SurfaceId ?? material.SurfaceId ?? CPlugSurface.MaterialId.Asphalt
            })];
            return copy;
        }

        private string OpenBorder(string texture)
        {
            var twin = DeckFamily.OpenBorderOf(texture);
            return gameMaterials.Exists(twin) ? twin : texture;
        }

        private DressedSlot[] DressedSlots(PrefabParts.Part part, CPlugSurface shape, MaterialDressing dressing) =>
            [.. shape.Materials!.Select(material => material.References.Material.File is { } file ? Slot(geometry.Link(part, file.FilePath), dressing) : new DressedSlot(null, null))];

        private DressedSlot Slot(string link, MaterialDressing dressing)
        {
            if (GameMaterials.IsGameplayCollision(link))
            {
                return new DressedSlot(null, dressing.StripGameplay(link));
            }
            var dressed = dressing.Dress(link);
            if (string.Equals(dressed, link, System.StringComparison.OrdinalIgnoreCase))
            {
                return new DressedSlot(null, null);
            }
            var (physics, gameplay) = gameMaterials.SurfaceOf(dressed);
            return new DressedSlot(physics, gameplay);
        }

        /// <summary>
        /// Physics and gameplay ids assigned to a material slot.
        /// </summary>
        private sealed record DressedSlot(CPlugSurface.MaterialId? Physics, CPlugSurface.GameplayId? Gameplay);

        private SlotTreatment[] ShapeSlots(PrefabParts.Part part, CPlugSurface shape, DeckFamily? family, SurfaceTarget target, MaterialDressing dressing) =>
            [.. shape.Materials!.Select(material => ShapeSlot(part, material, family, target, dressing))];

        private SlotTreatment ShapeSlot(PrefabParts.Part part, CPlugSurface.SurfMaterial material, DeckFamily? family, SurfaceTarget target, MaterialDressing dressing)
        {
            if (material.References.Material.File is not { } file)
            {
                var physics = material.Material?.SurfaceId ?? material.SurfaceId ?? CPlugSurface.MaterialId.Asphalt;
                var surfaced = family is null && SurfaceRules.ShouldSurfaceItem(true, false, physics != CPlugSurface.MaterialId.NotCollidable);
                return surfaced
                    ? new SlotTreatment(true, target.Physics, null)
                    : new SlotTreatment(false, physics, null);
            }
            var link = geometry.Link(part, file.FilePath);
            var gameplayCollision = GameMaterials.IsGameplayCollision(link);
            var physicsOfLink = gameplayCollision ? CPlugSurface.MaterialId.NotCollidable : gameMaterials.PhysicsOf(dressing.Dress(link));
            var isDeck = family is not null && (family.IsDeck(link) || family.DeckOverlay(link) is not null || DeckFamily.IsOpenBorder(link));
            var surfacedLink = family is null
                ? SurfaceRules.ShouldSurfaceItem(true, gameplayCollision, !gameplayCollision && physicsOfLink != CPlugSurface.MaterialId.NotCollidable)
                : gameplayCollision || isDeck;
            return surfacedLink
                ? new SlotTreatment(true, target.Physics, gameplayCollision ? dressing.StripGameplay(link) : null)
                : new SlotTreatment(false, physicsOfLink, null);
        }

        private static CPlugSolid2Model.PreLightGen PreLight(CPlugSolid2Model.PreLightGen source, float metersPerUv, LightmapAtlas.Layout layout) => new()
        {
            Version = source.Version,
            U01 = source.U01,
            U02 = metersPerUv,
            U03 = source.U03,
            U04 = source.U04,
            U05 = source.U05,
            U06 = layout.Max.X,
            U07 = layout.Max.Y,
            U08 = source.U08,
            U09 = source.U09,
            U10 = source.U10,
            U11 = source.U11,
            SpriteCount = source.SpriteCount,
            U12 = source.U12,
            UvGroups = source.UvGroups
        };

        private static CPlugVisual3D DecalCopy(CPlugVisual3D visual)
        {
            var copy = VisualTransform.Detached(visual.CloneWithVisuals());
            var sets = copy.VertexStreams![0].UVs!;
            if (sets.Count > 2)
            {
                sets[0] = [.. sets[sets.Keys.Max() - 1]];
            }
            return copy;
        }
    }
}
