using Tman.Core.Catalog;
using Tman.Core.Surfaces;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for swapping a platform's surface family while keeping its shape.
    /// </summary>
    public class PlatformTwinTests
    {
        [Fact]
        public void PlatformsSwitchFamilyAndKeepTheirShape()
        {
            Assert.Equal(Blocks.PlatformPlasticSlope2Straight, SurfaceRules.PlatformTwin(Blocks.PlatformTechSlope2Straight, Surface.Plastic));
            Assert.Equal(Blocks.PlatformDirtCheckpoint, SurfaceRules.PlatformTwin(Blocks.PlatformGrassCheckpoint, Surface.Dirt));
            Assert.Equal(Blocks.PlatformTechBase, SurfaceRules.PlatformTwin(Blocks.PlatformIceBase, Surface.Road));
        }

        [Fact]
        public void PlatformsAlreadyOfTheTargetFamilyAreLeftAlone()
        {
            Assert.Null(SurfaceRules.PlatformTwin(Blocks.PlatformPlasticBase, Surface.Plastic));
            Assert.Null(SurfaceRules.PlatformTwin(Blocks.PlatformWaterBase, Surface.Plastic));
        }

        [Fact]
        public void NonPlatformBlocksHaveNoPlatformTwin()
        {
            Assert.Null(SurfaceRules.PlatformTwin(Blocks.RoadTechStraight, Surface.Plastic));
        }
    }
}
