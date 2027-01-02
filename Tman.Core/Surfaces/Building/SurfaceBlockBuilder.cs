using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using GBX.NET;
using GBX.NET.Components;
using GBX.NET.Engines.Game;
using GBX.NET.Engines.GameData;
using GBX.NET.Engines.Meta;
using GBX.NET.Engines.MwFoundations;
using GBX.NET.Engines.Plug;
using Tman.Core.Catalog;
using Tman.Core.Game;
using Microsoft.Extensions.Logging;
using Tman.Paks;

namespace Tman.Core.Surfaces.Building
{
    internal sealed class SurfaceBlockBuilder(IPakStore paks, IAssets assets, GameMaterials materials, SurfaceBlockMesh mesh, ILogger<SurfaceBlockBuilder> logger)
    {
        private const string Template = "SurfaceBlock.Block.Gbx";

        private const string InvisibleTemplate = "InvisibleItem.Item.Gbx";

        private const string CollisionMaterialTemplate = @"Stadium\Media\Modifier\Turbo2\Collision.Material.Gbx";

        private const string TerrainModifierExtension = ".TerrainModifier.Gbx";

        private const string GameSkinExtension = ".GameSkin.gbx";

        private const string DynaObjectExtension = ".DynaObject.Gbx";

        private const string PillarFolder = @"GameCtnBlockInfo\GameCtnBlockInfoPillar";

        private const string ClipFolder = @"GameCtnBlockInfo\GameCtnBlockInfoClip";

        private const string FlatFolder = @"GameCtnBlockInfo\GameCtnBlockInfoFlat";

        private const string FrontierFolder = @"GameCtnBlockInfo\GameCtnBlockInfoFrontier";

        private const string TransitionFolder = @"GameCtnBlockInfo\GameCtnBlockInfoTransition";

        private static readonly string[] IndexedFolders = [PillarFolder, ClipFolder, FlatFolder, FrontierFolder, TransitionFolder];

        private static readonly string[] BlockInfoFolders = [@"GameCtnBlockInfo\GameCtnBlockInfoClassic", .. IndexedFolders];

        private const char ExtensionStart = '.';

        private static readonly string[] BlockInfoExtensions = [".EDClassic.Gbx", ".EDClip.Gbx", ".EDHorizontalClip.Gbx", ".EDVerticalClip.Gbx", ".EDFlat.Gbx", ".EDFrontier.Gbx", ".EDTransition.Gbx"];

        private const int BlockInfoDepth = 3;

        private const string StadiumFolder = "Stadium";

        private const string ItemsFolder = "Items";

        private const string ItemExtension = ".Item.Gbx";

        private static readonly string[] EntityExtensions = [".Prefab.Gbx", ".StaticObject.Gbx", ".VegetTreeModel.Gbx"];

        private static readonly string[] SilentEntityExtensions = [".DynaObject.Gbx", ".VegetTreeModel.Gbx", ".FxSys.Gbx"];

        private const byte StaticObjectFlag = 1;

        private const byte TriggerFlag = 2;

        private const byte SpawnFlag = 4;

        private const int SpecialTriggerVersion = 2;

        private readonly Lazy<BlockInfoIndex> blockInfos = new(() => BlockInfoIndex.Of(paks));

        private readonly Lazy<Dictionary<string, string>> items = new(() => ItemIndex(paks));

        private readonly Lazy<Dictionary<string, string>> filesByName = new(() => FileIndex(paks));

        public byte[]? Build(SurfaceBlockFile file)
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();
                var bytes = BuildUnchecked(file);
                logger.LogDebug("Built {Block} ({Size} bytes) in {Elapsed} ms", file.Name, bytes?.Length ?? 0, stopwatch.ElapsedMilliseconds);
                return bytes;
            }
            catch (Exception exception) when (exception is not InvalidOperationException)
            {
                throw new InvalidOperationException($"Cannot build {file.FileName}: {exception.Message}", exception);
            }
        }

        public byte[]? BuildCustomItem(SurfaceBlockFile file, byte[] item)
        {
            try
            {
                using var stream = new MemoryStream(item);
                var gbx = Gbx.Parse<CGameItemModel>(stream);
                if (file.Invisible && gbx.Node.EntityModel is CPlugPrefab prefab)
                {
                    return InvisibleCustomPrefab(file, gbx, prefab);
                }
                if (gbx.Node.EntityModel is not CGameCommonItemEntityModel { StaticObject: CPlugStaticObjectModel model })
                {
                    return null;
                }
                var parts = new List<PrefabParts.Part> { new(model, gbx, file.Ident, Vec3.Zero, Quat.Identity) };
                return mesh.Collision(parts, null) is { Shape: not null } collision ? InvisibleShell(file, Shown(file, collision, parts)) : [];
            }
            catch (Exception exception) when (exception is not InvalidOperationException)
            {
                throw new InvalidOperationException($"Cannot build {file.FileName}: {exception.Message}", exception);
            }
        }

        private byte[]? BuildUnchecked(SurfaceBlockFile file)
        {
            if (file.Item)
            {
                return file.Invisible ? InvisibleItem(file) : SurfacedItem(file);
            }
            if (BlockInfo(file.Block.Archetype, file.Collection) is not var (infoPath, info))
            {
                return file.Invisible ? null : throw new InvalidOperationException($"No block definition for {file.Block.Archetype.Id} in {file.Collection}");
            }
            var indexed = IndexedFolders.Any(folder => infoPath.Contains(folder, StringComparison.OrdinalIgnoreCase));
            var variant = Variant(info, file.Ground, indexed ? 0 : file.AdditionalVariant) ?? throw new InvalidOperationException($"{file.Block.Archetype.Id} has no {(file.Ground ? "ground" : "air")} variant {file.AdditionalVariant}");
            var ancestor = paks.Open(infoPath)!.RefTable?.AncestorLevel ?? 0;
            var dressing = MaterialDressing.For(paks, materials, file.Collection, infoPath, info, ancestor);
            if (file.Block.Owner is { } owner && BlockInfo(owner, file.Collection) is var (ownerPath, ownerInfo))
            {
                dressing = dressing.With(MaterialDressing.For(paks, materials, file.Collection, ownerPath, ownerInfo, paks.Open(ownerPath)!.RefTable?.AncestorLevel ?? 0));
            }
            var parts = new List<PrefabParts.Part>();
            var triggers = new List<CPlugPrefab.EntRef>();
            string? triggering = null;
            var mobils = (variant.Mobils ?? []).Select(variations => variations.FirstOrDefault());
            foreach (var mobil in (indexed ? mobils.Skip(file.BaseVariant).Take(1) : mobils).OfType<CGameCtnBlockInfoMobil>().Where(mobil => mobil.References.PrefabFid.File is not null))
            {
                var prefab = PakStore.Logical(infoPath, ancestor, mobil.References.PrefabFid.File!.FilePath);
                var position = mobil.HasGeomTransformation ? mobil.GeomTranslation : Vec3.Zero;
                var rotation = mobil.HasGeomTransformation ? Transforms.FromEulerDegrees(mobil.GeomRotation) : Quat.Identity;
                parts.AddRange(PrefabParts.Collect(paks, prefab, position, rotation));
                if (file.Invisible && SpecialTriggers(prefab, dressing) is { Count: > 0 } placed)
                {
                    triggers.AddRange(placed.Select(trigger => Placed(trigger, position, rotation)));
                    triggering ??= prefab;
                }
                if (file.Invisible && info.WayPointType == CGameCtnBlockInfo.EWayPointType.None && variant.WaypointTriggerSolid is CPlugSolid { Tree: CPlugTree { Surface: CPlugSurface shape } } && triggering is null && paks.Open(prefab) is { Node: CPlugPrefab })
                {
                    var trigger = new NPlugTrigger_SSpecial { Version = SpecialTriggerVersion, TriggerShape = mesh.InlineSurface(shape, paks.Open(infoPath)!, infoPath, dressing, CollisionMaterial()) };
                    triggers.Add(new CPlugPrefab.EntRef { Model = trigger, Position = Vec3.Zero, Rotation = Quat.Identity, U01 = "" });
                    triggering = prefab;
                }
            }
            if (file.Block.Clip)
            {
                // A clip with nothing to hit has no surface to change, so it stays.
                return mesh.Collision(parts, dressing) is { Shape: not null } ? InvisibleShell(file, Merge(file, parts, infoPath, info, ancestor)) : null;
            }
            if (!file.Invisible)
            {
                return Shell(file, info, variant, Merge(file, parts, infoPath, info, ancestor), infoPath, ancestor);
            }
            return InvisibleShell(file, mesh.Collision(parts, dressing) is { Shape: not null } collision ? Shown(file, collision, parts) : null, triggers, triggering);
        }

        private CPlugStaticObjectModel Shown(SurfaceBlockFile file, CPlugStaticObjectModel model, IReadOnlyList<PrefabParts.Part> parts) =>
            file.Block.Surface == Surface.SeeThrough ? mesh.SeeThrough(model, parts) : model;

        // Custom prefab items, such as moving ones: hide each mesh and keep the shapes and motion as they are.
        private byte[]? InvisibleCustomPrefab(SurfaceBlockFile file, Gbx<CGameItemModel> item, CPlugPrefab prefab)
        {
            var hidden = 0;
            foreach (var entity in prefab.Ents)
            {
                switch (entity.Model)
                {
                    case CPlugDynaObjectModel { Mesh: { } solid } moving:
                        moving.Mesh = mesh.InvisibleSolid(solid, Extent(moving.DynaShape, moving.StaticShape));
                        hidden++;
                        break;
                    case CPlugStaticObjectModel { Mesh: CPlugSolid2Model solid } still:
                        still.Mesh = mesh.InvisibleSolid(solid, Extent(still.Shape));
                        hidden++;
                        break;
                }
            }
            if (hidden == 0)
            {
                return null;
            }
            item.Node.Ident = new Ident(file.Ident, CollectionIds.Of(file.Collection), file.RecordAuthor);
            item.Node.Name = file.Name;
            using var stream = new MemoryStream();
            item.Save(stream);
            return stream.ToArray();
        }

        private static List<Vec3> Extent(params CPlugSurface?[] shapes) =>
            [.. shapes.Select(shape => shape?.Surf).OfType<CPlugSurface.Mesh>().SelectMany(surface => surface.Vertices ?? [])];

        private byte[]? SurfacedItem(SurfaceBlockFile file)
        {
            if (ItemEntity(file.Block.Archetype.Id, file.Collection, file.BaseVariant) is not var (entity, dressing, _))
            {
                return null;
            }
            var parts = PrefabParts.Collect(paks, entity, Vec3.Zero, Quat.Identity);
            return InvisibleShell(file, mesh.Merge(parts, null, file.Block.Archetype, file.Block.Surface, SurfaceTarget.Of(file.Block.Surface), dressing));
        }

        private byte[]? InvisibleItem(SurfaceBlockFile file)
        {
            if (ItemEntity(file.Block.Archetype.Id, file.Collection, file.BaseVariant) is not var (entity, dressing, skin))
            {
                return null;
            }
            if (Kinematic(entity, dressing, skin) is { } moving)
            {
                return InvisiblePrefabShell(file, moving);
            }
            if (Animated(entity))
            {
                return null;
            }
            var parts = PrefabParts.Collect(paks, entity, Vec3.Zero, Quat.Identity);
            return InvisibleShell(file, mesh.Collision(parts, dressing) is { Shape: not null } model ? Shown(file, model, parts) : null, SpecialTriggers(entity, dressing), entity);
        }

        private byte[] InvisibleShell(SurfaceBlockFile file, CPlugStaticObjectModel? collision, IReadOnlyList<CPlugPrefab.EntRef> triggers, string? source)
        {
            if (triggers.Count == 0 || source is null)
            {
                return collision is not null ? InvisibleShell(file, collision) : [];
            }
            var prefab = ((CPlugPrefab)paks.Open(source)!.Node!).CloneWithoutEntities();
            prefab.Ents = [.. (collision is null ? [] : new[] { new CPlugPrefab.EntRef { Model = collision, Position = Vec3.Zero, Rotation = Quat.Identity, U01 = "" } }), .. triggers];
            return InvisiblePrefabShell(file, prefab);
        }

        private static CPlugPrefab.EntRef Placed(CPlugPrefab.EntRef entity, Vec3 position, Quat rotation) =>
            new() { Model = entity.Model, Position = position + Transforms.Rotate(rotation, entity.Position), Rotation = Transforms.Multiply(rotation, entity.Rotation), U01 = entity.U01 };

        private List<CPlugPrefab.EntRef> SpecialTriggers(string path, MaterialDressing dressing)
        {
            var triggers = new List<CPlugPrefab.EntRef>();
            if (paks.Open(path) is not { Node: CPlugPrefab prefab } gbx)
            {
                return triggers;
            }
            foreach (var entity in prefab.Ents)
            {
                if (entity.Model is not NPlugTrigger_SSpecial special)
                {
                    continue;
                }
                var (shape, owner, ownerPath) = special.TriggerShape is { } inline ? (inline, gbx, path)
                    : special.References.TriggerShape.File is { } file && PakStore.Logical(path, gbx.RefTable!.AncestorLevel, file.FilePath) is var shapePath && paks.Open(shapePath) is { Node: CPlugSurface referenced } shapeGbx ? (referenced, shapeGbx, shapePath)
                    : (null, gbx, path);
                if (shape is null)
                {
                    continue;
                }
                var trigger = special.CloneWithoutShape();
                trigger.TriggerShape = mesh.InlineSurface(shape, owner, ownerPath, dressing, CollisionMaterial());
                triggers.Add(new CPlugPrefab.EntRef { Model = trigger, Position = entity.Position, Rotation = entity.Rotation, U01 = entity.U01 });
            }
            return triggers;
        }

        private CPlugPrefab? Kinematic(string path, MaterialDressing dressing, IReadOnlyDictionary<string, string> skin)
        {
            if (paks.Open(path) is not { Node: CPlugPrefab prefab } gbx || !prefab.Ents.Any(entity => entity.References.Model.File?.FilePath.EndsWith(DynaObjectExtension, StringComparison.OrdinalIgnoreCase) == true))
            {
                return null;
            }
            var ents = new List<CPlugPrefab.EntRef>();
            foreach (var entity in prefab.Ents)
            {
                if (entity.References.Model.File is not { } file)
                {
                    return null;
                }
                var logical = PakStore.Logical(path, gbx.RefTable!.AncestorLevel, file.FilePath);
                logical = skin.GetValueOrDefault(logical, logical);
                CMwNod? model = paks.Open(logical) is { } node ? node.Node switch
                {
                    CPlugDynaObjectModel dyna => InvisibleDyna(dyna, node, logical, dressing),
                    NPlugDyna_SKinematicConstraint constraint => constraint.DeepClone(),
                    _ => null
                } : null;
                if (model is null)
                {
                    return null;
                }
                ents.Add(new CPlugPrefab.EntRef { Model = model, Position = entity.Position, Rotation = entity.Rotation, Params = entity.Params, U01 = entity.U01 });
            }
            var copy = prefab.CloneWithoutEntities();
            copy.Ents = [.. ents];
            return copy;
        }

        private CPlugDynaObjectModel? InvisibleDyna(CPlugDynaObjectModel dyna, Gbx owner, string path, MaterialDressing dressing)
        {
            var ancestor = owner.RefTable?.AncestorLevel ?? 0;
            T? Load<T>(T? inline, GbxRefTableFile? file) where T : CMwNod => inline ?? (file is null ? null : paks.Open(PakStore.Logical(path, ancestor, file.FilePath))?.Node as T);
            if (Load(dyna.Mesh, dyna.References.Mesh.File) is not { } solid)
            {
                return null;
            }
            var copy = dyna.CloneWithoutGeometry();
            var dynaShape = Load(dyna.DynaShape, dyna.References.DynaShape.File);
            var staticShape = Load(dyna.StaticShape, dyna.References.StaticShape.File);
            copy.DynaShape = dynaShape is null ? null : mesh.InlineSurface(dynaShape, owner, path, dressing, CollisionMaterial());
            copy.StaticShape = staticShape is null ? null : mesh.InlineSurface(staticShape, owner, path, dressing, CollisionMaterial());
            var extent = new[] { dynaShape, staticShape }.Select(shape => shape?.Surf).OfType<CPlugSurface.Mesh>().SelectMany(surface => surface.Vertices ?? []).ToList();
            copy.Mesh = mesh.InvisibleSolid(solid, extent);
            return copy;
        }

        private CPlugMaterial CollisionMaterial() => paks.Open(CollisionMaterialTemplate)?.Node as CPlugMaterial ?? throw new InvalidOperationException($"Missing {CollisionMaterialTemplate}");

        private IReadOnlyDictionary<string, string> SkinRemap(string modifierPath)
        {
            var remap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (paks.Open(modifierPath) is not { } modifier || modifier.RefTable?.Files.FirstOrDefault(file => file.FilePath.EndsWith(GameSkinExtension, StringComparison.OrdinalIgnoreCase)) is not { } skinFile)
            {
                return remap;
            }
            if (paks.Open(PakStore.Logical(modifierPath, modifier.RefTable.AncestorLevel, skinFile.FilePath))?.Node is not CPlugGameSkin skin)
            {
                return remap;
            }
            foreach (var fid in skin.HeaderFids ?? [])
            {
                if (fid.Path is not { } original)
                {
                    continue;
                }
                var name = PakPath.Name(original);
                var extension = name[name.IndexOf(ExtensionStart)..];
                if (filesByName.Value.TryGetValue(fid.Name + extension, out var replacement))
                {
                    remap[original] = replacement;
                }
            }
            return remap;
        }

        private static Dictionary<string, string> FileIndex(IPakStore paks)
        {
            var index = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in paks.Entries)
            {
                index.TryAdd(entry.Split(PakPath.Separator)[^1], entry);
            }
            return index;
        }

        private byte[] InvisiblePrefabShell(SurfaceBlockFile file, CPlugPrefab prefab)
        {
            using var template = assets.Open(Assets.Template(InvisibleTemplate));
            var item = Gbx.Parse<CGameItemModel>(template);
            item.Node.Ident = new Ident(file.Ident, CollectionIds.Of(file.Collection), file.RecordAuthor);
            item.Node.Name = file.Name;
            item.Node.PageName = file.Block.Archetype.Id;
            item.Node.Description = file.Block.Name;
            item.Node.EntityModel = prefab;
            using var stream = new MemoryStream();
            item.Save(stream);
            return stream.ToArray();
        }

        private (string Entity, MaterialDressing Dressing, IReadOnlyDictionary<string, string> Skin)? ItemEntity(string id, Collections collection, int variant)
        {
            foreach (var environment in collection == Collections.Stadium ? [StadiumFolder] : new[] { collection.ToString(), StadiumFolder })
            {
                if (!items.Value.TryGetValue(PakPath.Join(environment, id), out var path) || paks.Open(path) is not { } gbx)
                {
                    continue;
                }
                var ancestor = gbx.RefTable?.AncestorLevel ?? 0;
                var modifier = (gbx.Node as CGameItemModel)?.References.MaterialModifier.File?.FilePath;
                var dressing = MaterialDressing.For(paks, materials, collection, path, ancestor, modifier);
                var skin = modifier is not null && !modifier.EndsWith(TerrainModifierExtension, StringComparison.OrdinalIgnoreCase) ? SkinRemap(PakStore.Logical(path, ancestor, modifier)) : new Dictionary<string, string>();
                if (gbx.Node is CGameItemModel { EntityModel: NPlugItem_SVariantList list })
                {
                    return (list.Variants?.ElementAtOrDefault(variant) ?? list.Variants?.FirstOrDefault())?.References.EntityModel.File is { } file ? (PakStore.Logical(path, ancestor, file.FilePath), dressing, skin) : null;
                }
                var entities = (gbx.RefTable?.Files ?? []).Where(file => EntityExtensions.Any(extension => file.FilePath.EndsWith(extension, StringComparison.OrdinalIgnoreCase))).ToList();
                return entities.Count == 1 ? (PakStore.Logical(path, ancestor, entities[0].FilePath), dressing, skin) : null;
            }
            return null;
        }

        private bool Animated(string path)
        {
            if (paks.Open(path) is not { Node: CPlugPrefab prefab } gbx)
            {
                return false;
            }
            foreach (var entity in prefab.Ents)
            {
                if (entity.Model is { } model && model is not (CPlugStaticObjectModel or NPlugTrigger_SSpecial))
                {
                    return true;
                }
                if (entity.References.Model.File?.FilePath is not { } file || SilentEntityExtensions.Any(extension => file.EndsWith(extension, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }
                if (!EntityExtensions.Any(extension => file.EndsWith(extension, StringComparison.OrdinalIgnoreCase)) || Animated(PakStore.Logical(path, gbx.RefTable!.AncestorLevel, file)))
                {
                    return true;
                }
            }
            return false;
        }

        private static Dictionary<string, string> ItemIndex(IPakStore paks)
        {
            var index = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in paks.Entries)
            {
                var segments = entry.Split(PakPath.Separator);
                if (segments.Length > 2 && segments[1] == ItemsFolder && entry.EndsWith(ItemExtension, StringComparison.OrdinalIgnoreCase))
                {
                    index.TryAdd(PakPath.Join(segments[0], segments[^1][..^ItemExtension.Length]), entry);
                }
            }
            return index;
        }

        private CPlugStaticObjectModel Merge(SurfaceBlockFile file, List<PrefabParts.Part> parts, string infoPath, CGameCtnBlockInfo info, int ancestor)
        {
            var family = DeckFamily.Of(file.Block.Archetype) ?? throw new InvalidOperationException($"{file.Block.Archetype.Id} is not a road kind");
            var dressing = MaterialDressing.For(paks, materials, file.Collection, infoPath, info, ancestor);
            if (file.Block.Clip && file.Block.Owner?.Id.EndsWith("PenaltyDirt", StringComparison.Ordinal) == true)
            {
                dressing = dressing.WithDirtPenalty();
            }
            return mesh.Merge(parts, family, file.Block.Archetype, file.Block.Surface, SurfaceTarget.Of(file.Block.Surface), dressing);
        }

        private byte[] InvisibleShell(SurfaceBlockFile file, CPlugStaticObjectModel model)
        {
            using var template = assets.Open(Assets.Template(InvisibleTemplate));
            var item = Gbx.Parse<CGameItemModel>(template);
            item.Node.Ident = new Ident(file.Ident, CollectionIds.Of(file.Collection), file.RecordAuthor);
            item.Node.Name = file.Name;
            item.Node.PageName = file.Block.Archetype.Id;
            item.Node.Description = file.Block.Name;
            ((CGameCommonItemEntityModel)item.Node.EntityModel!).StaticObject = model;
            using var stream = new MemoryStream();
            item.Save(stream);
            return stream.ToArray();
        }

        private byte[] Shell(SurfaceBlockFile file, CGameCtnBlockInfo info, CGameCtnBlockInfoVariant variant, CPlugStaticObjectModel model, string infoPath, int ancestor)
        {
            using var template = assets.Open(Assets.Template(Template));
            var item = Gbx.Parse<CGameItemModel>(template);
            var collection = CollectionIds.Of(file.Collection);
            item.Node.Ident = new Ident(file.Ident, collection, file.RecordAuthor);
            item.Node.Name = file.Name;
            item.Node.PageName = file.Block.Archetype.Id;
            item.Node.Description = file.Block.Name;
            item.Node.IconWebP = info.IconWebP;
            item.Node.WaypointType = (CGameItemModel.EWaypointType)info.WayPointType;
            var edition = (CGameBlockItem)item.Node.EntityModelEdition!;
            edition.ArchetypeBlockInfoId = file.Block.Archetype.Id;
            edition.ArchetypeBlockInfoCollectionId = collection;
            var properties = new CGameBlockItem.MobilProperties { Flags = StaticObjectFlag, StaticObject = model };
            if (info.WayPointType != CGameCtnBlockInfo.EWayPointType.None)
            {
                if (TriggerShapeFile(variant) is { } triggerFile && paks.Open(PakStore.Logical(infoPath, ancestor, triggerFile.FilePath)) is { Node: CPlugSurface trigger } triggerGbx)
                {
                    properties.Shape = mesh.TriggerShape(trigger, triggerGbx, PakStore.Logical(infoPath, ancestor, triggerFile.FilePath));
                    properties.Flags |= TriggerFlag;
                }
                if (SpawnBox(variant) is { } spawn && spawn != default)
                {
                    properties.U01 = spawn;
                    properties.Flags |= SpawnFlag;
                }
            }
            edition.CustomizedVariants[0] = new CGameBlockItem.Mobil { Id = SurfaceBlockKey.Of(file.Ground, file.AdditionalVariant), Properties = properties };
            using var stream = new MemoryStream();
            item.Save(stream);
            return stream.ToArray();
        }

        private sealed record BlockInfoIndex(Dictionary<string, string> ByFileName, Dictionary<string, string> ByRenamedId)
        {
            public static BlockInfoIndex Of(IPakStore paks)
            {
                var byFileName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var entry in paks.Entries)
                {
                    var segments = entry.Split(PakPath.Separator);
                    if (segments.Length > BlockInfoDepth && BlockInfoFolders.Contains(PakPath.Join(segments[1], segments[2])) && BlockInfoExtensions.Any(extension => entry.EndsWith(extension, StringComparison.OrdinalIgnoreCase)))
                    {
                        byFileName.TryAdd(PakPath.Join(segments[0], segments[^1][..segments[^1].IndexOf(ExtensionStart)]), entry);
                    }
                }
                var byRenamedId = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var (key, path) in byFileName)
                {
                    if (paks.Open(path)?.Node is CGameCtnBlockInfo info && !string.Equals(info.Ident.Id, PakPath.Name(key), StringComparison.OrdinalIgnoreCase))
                    {
                        byRenamedId.TryAdd(PakPath.Join(PakPath.Environment(key), info.Ident.Id), path);
                    }
                }
                return new BlockInfoIndex(byFileName, byRenamedId);
            }

            public string? Path(string key) => ByFileName.TryGetValue(key, out var path) || ByRenamedId.TryGetValue(key, out path) ? path : null;
        }

        private (string Path, CGameCtnBlockInfo Info)? BlockInfo(Block archetype, Collections collection)
        {
            foreach (var environment in collection == Collections.Stadium ? [StadiumFolder] : new[] { collection.ToString(), StadiumFolder })
            {
                var key = PakPath.Join(environment, archetype.Id);
                if (blockInfos.Value.Path(key) is { } path && paks.Open(path)?.Node is CGameCtnBlockInfo info)
                {
                    return (path, info);
                }
            }
            return null;
        }

        private static GbxRefTableFile? TriggerShapeFile(CGameCtnBlockInfoVariant variant) =>
            variant.Chunks.OfType<CGameCtnBlockInfoVariant.Chunk0315B006>().FirstOrDefault()?.References.U03.File;

        private static BoxAligned? SpawnBox(CGameCtnBlockInfoVariant variant) =>
            variant.Chunks.OfType<CGameCtnBlockInfoVariant.Chunk0315B008>().FirstOrDefault()?.U02;

        private static CGameCtnBlockInfoVariant? Variant(CGameCtnBlockInfo info, bool ground, int additional) => (ground, additional) switch
        {
            (true, 0) => info.VariantBaseGround,
            (false, 0) => info.VariantBaseAir,
            (true, _) => info.AdditionalVariantsGround?.ElementAtOrDefault(additional - 1),
            (false, _) => info.AdditionalVariantsAir?.ElementAtOrDefault(additional - 1)
        };
    }
}
