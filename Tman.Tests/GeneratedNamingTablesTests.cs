using Tman.Core.Catalog;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for the game's naming convention tables generated into the catalog.
    /// </summary>
    public class GeneratedNamingTablesTests
    {
        [Fact]
        public void PenaltyKindsMapToTheirPlainStraight()
        {
            Assert.Equal(Blocks.RoadTechStraight, Blocks.PlainOfPenalty["RoadTechPenalty"]);
            Assert.False(Blocks.PlainOfPenalty.ContainsKey("RoadTechSlopeDownPenaltyHFC"));
        }

        [Fact]
        public void PlatformFamilyTableNamesTheWaterFamily()
        {
            Assert.Equal("Water", Blocks.PlatformFamilyOf["PlatformWaterBase"]);
        }

        [Fact]
        public void PlatformTwinsMapTheSameShapeBetweenFamilies()
        {
            Assert.Equal(Blocks.PlatformPlasticSlope2Straight, Blocks.PlatformTwins[("PlatformTechSlope2Straight", "Plastic")]);
        }

        [Fact]
        public void SpecialGatesCombineTheWaypointAndEffectGate()
        {
            Assert.Equal(Items.GateSpecial16mBoost, Items.SpecialGates[("GateCheckpointCenter16m", "GateSpecialBoost")]);
        }

        [Fact]
        public void SkinnedCustomItemsMapTheFileAndEnvironmentToItsTwin()
        {
            Assert.Equal(Custom.CheckpointExpandableBottomBlueBay, Custom.Skinned[("CheckpointExpandableBottom.Item.Gbx", Collections.BlueBay)]);
        }
    }
}
