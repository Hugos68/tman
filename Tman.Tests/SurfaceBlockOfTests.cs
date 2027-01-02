using Tman.Core.Catalog;
using Tman.Core.Surfaces;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for deciding which block kinds are rebuilt as a custom surface block.
    /// </summary>
    public class SurfaceBlockOfTests
    {
        [Fact]
        public void RoadKindsGetASurfaceBlockUnlessAlreadyThatSurface()
        {
            Assert.Equal(new SurfaceBlock(Surface.Plastic, Blocks.RoadTechStart), SurfaceRules.SurfaceBlockOf(Blocks.RoadTechStart, Surface.Plastic));
            Assert.Equal("PlasticRoadTechStart", SurfaceRules.SurfaceBlockOf(Blocks.RoadTechStart, Surface.Plastic)!.Name);
            Assert.NotNull(SurfaceRules.SurfaceBlockOf(Blocks.OpenDirtRoadCurve1, Surface.Plastic));
            Assert.Null(SurfaceRules.SurfaceBlockOf(Blocks.RoadTechStart, Surface.Road));
            Assert.Null(SurfaceRules.SurfaceBlockOf(Blocks.RoadDirtStraight, Surface.Dirt));
        }

        [Fact]
        public void DecorationBlocksHaveNoSurfaceBlock()
        {
            Assert.Null(SurfaceRules.SurfaceBlockOf(Blocks.DecoWallBasePillar, Surface.Plastic));
        }

        [Fact]
        public void MixedRoadTransitionsAreRebuiltForRoad()
        {
            Assert.NotNull(SurfaceRules.SurfaceBlockOf(Blocks.RoadTechToRoadBump, Surface.Road));
            Assert.NotNull(SurfaceRules.SurfaceBlockOf(Blocks.RoadTechToRoadDirt, Surface.Road));
            Assert.NotNull(SurfaceRules.SurfaceBlockOf(Blocks.RoadTechToRoadIce, Surface.Road));
            Assert.NotNull(SurfaceRules.SurfaceBlockOf(Blocks.RoadTechToThemeSnowRoad, Surface.Road));
            Assert.Null(SurfaceRules.SurfaceBlockOf(Blocks.RoadTechStart, Surface.Road));
        }
    }
}
