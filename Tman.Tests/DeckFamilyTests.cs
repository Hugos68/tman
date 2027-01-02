using Tman.Core.Catalog;
using Tman.Core.Surfaces;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for grouping road and platform kinds by their deck material.
    /// </summary>
    public class DeckFamilyTests
    {
        [Fact]
        public void PlatformsAndOpenRoadsArePlatformLike()
        {
            Assert.True(DeckFamily.Of(Blocks.PlatformTechBase)!.IsPlatform);
            Assert.True(DeckFamily.Of(Blocks.OpenTechRoadStraight)!.IsPlatform);
        }

        [Fact]
        public void RoadsAreNotPlatformLike()
        {
            Assert.False(DeckFamily.Of(Blocks.RoadTechStraight)!.IsPlatform);
        }

        [Fact]
        public void PillarsHaveNoDeckFamily()
        {
            Assert.Null(DeckFamily.Of(Blocks.DecoWallBasePillar));
        }

        [Fact]
        public void TransitionsBelongToTheirDeckFamily()
        {
            Assert.NotNull(DeckFamily.Of(Blocks.RoadTechToRoadBump));
        }

        [Fact]
        public void OpenBorderLinksAreRecognised()
        {
            Assert.True(DeckFamily.IsOpenBorder(@"Stadium\Media\Material\OpenTechBorders"));
            Assert.False(DeckFamily.IsOpenBorder(@"Stadium\Media\Material\RoadTech"));
        }

        [Fact]
        public void OpenBorderOfKeepsTheDeckFolder()
        {
            Assert.Equal(@"Stadium\Media\Material\OpenTechBorders", DeckFamily.OpenBorderOf(@"Stadium\Media\Material\RoadTech"));
        }

        [Fact]
        public void DeckOverlaysStripTheSurfaceSuffix()
        {
            var family = DeckFamily.Of(Blocks.RoadTechStraight)!;
            Assert.Equal(@"Stadium\Media\Material\Turbo", family.DeckOverlay(@"Stadium\Media\Material\TurboOnRoadTech"));
            Assert.Null(family.DeckOverlay(@"Stadium\Media\Material\RoadTech"));
        }
    }
}
