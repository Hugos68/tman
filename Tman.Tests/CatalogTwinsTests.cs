using Tman.Core.Catalog;
using Tman.Core.Maps.Geometry;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for twin lookups between catalog blocks and custom items.
    /// </summary>
    public class CatalogTwinsTests
    {
        [Fact]
        public void CustomItemsHaveAnEnvironmentTwin()
        {
            Assert.Equal(Custom.CheckpointExpandableBottomBlueBay, Custom.CheckpointExpandableBottom.For(Collections.BlueBay));
            Assert.Equal(Custom.CheckpointExpandableBottom, Custom.CheckpointExpandableBottom.For(Collections.Stadium));
            Assert.Equal(Custom.FinishFlag8m, Custom.FinishFlag8m.For(Collections.RedIsland));
        }

        [Fact]
        public void WaypointBlocksShareOneFamily()
        {
            Assert.Equal(Blocks.RoadTechCheckpoint, Blocks.RoadTechFinish.As(Waypoint.Checkpoint));
            Assert.Equal(Blocks.RoadTechCheckpoint, Blocks.RoadTechCheckpoint.As(Waypoint.Checkpoint));
            Assert.Null(Blocks.RoadTechStraight.As(Waypoint.Checkpoint));
        }

        [Fact]
        public void PlainBlocksDropTheWaypointKind()
        {
            Assert.Equal(Blocks.RoadTechStraight, Blocks.RoadTechCheckpoint.Plain);
            Assert.Equal((Blocks.RoadTechSlopeStraight, DirectionOffset.Half), Blocks.PlainOf["RoadTechCheckpointSlopeDown"]);
            Assert.Equal((Blocks.PlatformTechWallStraight4, DirectionOffset.Quarter), Blocks.PlainOf["PlatformTechWallCheckpointLeft"]);
            Assert.Equal((Blocks.RoadIceWithWallDiagLeftSwitchLeft, DirectionOffset.None), Blocks.PlainOf["RoadIceWithWallDiagLeftCheckpointRight"]);
        }
    }
}
