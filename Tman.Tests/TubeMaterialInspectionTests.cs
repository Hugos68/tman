using System;
using System.Linq;
using System.Text;
using GBX.NET.Engines.Game;
using GBX.NET.Engines.Plug;
using Tman.Core.Game;
using Tman.Core.Surfaces.Building;
using Tman.Paks;
using Xunit;

namespace Tman.Tests
{
    public class TubeMaterialInspectionTests
    {
        [Fact]
        public void InspectTubeMaterials()
        {
            using var paks = new PakStore(PakDirectory.Find());
            var itemPath = Assert.Single(paks.Entries.Where(path => path.EndsWith(@"Stadium\Items\InflatableTubeStraight.Item.Gbx", StringComparison.OrdinalIgnoreCase)));
            var gbx = paks.Open(itemPath)!;
            var item = Assert.IsType<CGameItemModel>(gbx.Node);
            var ancestor = gbx.RefTable?.AncestorLevel ?? 0;
            var entity = item.EntityModel is NPlugItem_SVariantList list
                ? PakStore.Logical(itemPath, ancestor, Assert.NotNull(list.Variants?.FirstOrDefault()?.References.EntityModel.File).FilePath)
                : PakStore.Logical(itemPath, ancestor, Assert.Single((gbx.RefTable?.Files ?? [])
                    .Where(file => file.FilePath.EndsWith(".Prefab.Gbx", StringComparison.OrdinalIgnoreCase)
                        || file.FilePath.EndsWith(".StaticObject.Gbx", StringComparison.OrdinalIgnoreCase))).FilePath);
            var materials = new GameMaterials(paks);
            var dressing = MaterialDressing.For(paks, materials, Catalog.Collections.Stadium, itemPath, ancestor, item.References.MaterialModifier.File?.FilePath);
            var geometry = new PartGeometry(paks, materials);
            var output = new StringBuilder();

            foreach (var part in PrefabParts.Collect(paks, entity, default, default))
            {
                var solid = geometry.Solid(part);
                var shape = geometry.Shape(part);
                var links = geometry.MaterialLinks(part, solid, shape);
                var collisionSlots = shape?.Surf is CPlugSurface.Mesh collision
                    ? collision.Triangles?.GroupBy(triangle => triangle.SurfaceIndex).ToDictionary(group => group.Key, group => group.Count())
                    : null;
                output.AppendLine(part.OwnerPath);
                for (var slot = 0; slot < links.Length; slot++)
                {
                    var dressed = dressing.Dress(links[slot]);
                    var physics = materials.PhysicsOf(dressed);
                    var visuals = solid.ShadedGeoms?.Count(geom => geom.MaterialIndex == slot) ?? 0;
                    var triangles = collisionSlots?.GetValueOrDefault(slot) ?? 0;
                    output.AppendLine($"{slot}: {links[slot]} => {dressed}; {physics}; visual geoms {visuals}; collision triangles {triangles}");
                }
            }

            throw new InvalidOperationException(output.ToString());
        }
    }
}
