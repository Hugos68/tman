using Tman.Core.Catalog;
using Tman.Core.Surfaces;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for deciding which game items and item materials receive a surface.
    /// </summary>
    public class ItemSurfacingTests
    {
        [Theory]
        [InlineData(false, true, true, false)]
        [InlineData(true, true, false, true)]
        [InlineData(true, false, true, true)]
        [InlineData(true, false, false, false)]
        public void OnlyCollisionBackedGameplayOrDrivableItemsAreSurfaced(bool hasCollision, bool gameplayCollision, bool drivable, bool expected)
        {
            Assert.Equal(expected, SurfaceRules.ShouldSurfaceItem(hasCollision, gameplayCollision, drivable));
        }

        [Fact]
        public void RegisteredItemFamiliesGetAReplacementItem()
        {
            Assert.Null(SurfaceRules.SurfaceItemOf(Blocks.RoadTechStraight, Surface.Grass));
            Assert.Equal(new SurfaceBlock(Surface.Grass, Block.Unlisted("InflatableTubeStraight")),
                SurfaceRules.SurfaceItemOf(Block.Unlisted("InflatableTubeStraight"), Surface.Grass));
            Assert.Equal(new SurfaceBlock(Surface.Grass, Block.Unlisted("InflatableMat4mToTube6mFlat")),
                SurfaceRules.SurfaceItemOf(Block.Unlisted("InflatableMat4mToTube6mFlat"), Surface.Grass));
            Assert.Null(SurfaceRules.SurfaceItemOf(Block.Unlisted("InflatableMat0To1mSlopeStraight1x1NoTube"), Surface.Grass));
            Assert.Null(SurfaceRules.SurfaceItemOf(Block.Unlisted("Bush"), Surface.Grass));
        }

        [Fact]
        public void OnlyTheConfiguredVisualOnlyMaterialIsSurfaced()
        {
            var tube = Block.Unlisted("InflatableTubeStraight");
            Assert.True(SurfaceRules.ShouldSurfaceVisualOnlyMaterial(tube, Surface.Grass, @"Stadium\Media\Material\ItemInflatableTube"));
            Assert.False(SurfaceRules.ShouldSurfaceVisualOnlyMaterial(tube, Surface.Grass, @"Stadium\Media\Material\TechnicsTrims"));
            Assert.False(SurfaceRules.ShouldSurfaceVisualOnlyMaterial(tube, Surface.Grass, @"Stadium\Media\Material\Pylon"));
            Assert.False(SurfaceRules.ShouldSurfaceVisualOnlyMaterial(tube, Surface.Invisible, @"Stadium\Media\Material\ItemInflatableTube"));
        }
    }
}
