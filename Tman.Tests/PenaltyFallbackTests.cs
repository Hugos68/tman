using Tman.Core.Catalog;
using Tman.Core.Surfaces;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for falling back from penalty block kinds to their plain straight.
    /// </summary>
    public class PenaltyFallbackTests
    {
        [Fact]
        public void PenaltyKindsFallBackToTheirPlainStraight()
        {
            Assert.Equal(Blocks.RoadTechSlopeStraight, SurfaceRules.PlainOfPenalty(Blocks.RoadTechSlopePenaltyDirt));
            Assert.Equal(Blocks.RoadTechStraight, SurfaceRules.PlainOfPenalty(Blocks.RoadTechPenalty));
            Assert.Equal(Blocks.RoadDirtTiltStraight, SurfaceRules.PlainOfPenalty(Blocks.RoadDirtTiltPenaltyIce));
        }

        [Fact]
        public void KindsWithoutAPlainStraightHaveNoFallback()
        {
            Assert.Null(SurfaceRules.PlainOfPenalty(Blocks.RoadTechDiagLeftPenalty));
            Assert.Null(SurfaceRules.PlainOfPenalty(Blocks.RoadTechSlopeDownPenaltyHFC));
            Assert.Null(SurfaceRules.PlainOfPenalty(Blocks.RoadTechStraight));
        }
    }
}
