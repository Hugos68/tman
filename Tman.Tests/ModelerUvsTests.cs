using System.Collections.Generic;
using GBX.NET;
using GBX.NET.Engines.Plug;
using Tman.Core.Surfaces;
using Tman.Core.Surfaces.Building;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for projecting modeler textures over whole-block bounds.
    /// </summary>
    public class ModelerUvsTests
    {
        [Fact]
        public void ProjectionUsesWholeBlockBoundsAndPreservesOtherUvChannels()
        {
            var look = new ModelerLook(
                3,
                3,
                3,
                2,
                CPlugMaterialUserInst.ETexAddress.Clamp,
                new Vec2(0.2f, 0.8f),
                new Vec2(0.4f, -0.6f));
            var deckLightmapUvs = new[] { new Vec2(0.1f, 0.2f), new Vec2(0.3f, 0.4f) };
            var deck = new CPlugVisualIndexed
            {
                VertexStreams =
                [
                    new CPlugVertexStream
                    {
                        Positions = [new Vec3(2, 0, 2), new Vec3(8, 0, 8)],
                        UVs = new SortedDictionary<int, Vec2[]>
                        {
                            [0] = [new Vec2(0, 0), new Vec2(1, 1)],
                            [1] = deckLightmapUvs
                        }
                    }
                ]
            };
            var blockBounds = new CPlugVisualIndexed
            {
                VertexStreams =
                [
                    new CPlugVertexStream
                    {
                        Positions = [new Vec3(0, 0, 0), new Vec3(10, 0, 10)],
                        UVs = new SortedDictionary<int, Vec2[]> { [0] = [new Vec2(0.5f, 0.5f), new Vec2(0.5f, 0.5f)] }
                    }
                ]
            };

            ModelerUvs.Project([deck], [deck, blockBounds], look);

            var projectedUvs = deck.VertexStreams![0].UVs![0];
            Assert.Equal(0.28f, projectedUvs[0].X, 5);
            Assert.Equal(0.68f, projectedUvs[0].Y, 5);
            Assert.Equal(0.52f, projectedUvs[1].X, 5);
            Assert.Equal(0.32f, projectedUvs[1].Y, 5);
            Assert.Equal(deckLightmapUvs, deck.VertexStreams[0].UVs[1]);
            Assert.Equal(new[] { new Vec2(0.5f, 0.5f), new Vec2(0.5f, 0.5f) }, blockBounds.VertexStreams![0].UVs![0]);
        }
    }
}
