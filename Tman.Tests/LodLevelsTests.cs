using Tman.Core.Surfaces.Building;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for merging and remapping level-of-detail masks.
    /// </summary>
    public class LodLevelsTests
    {
        [Fact]
        public void MergeIsTheSortedDistinctUnionUpToThreeDistances()
        {
            Assert.Equal([64f, 128f, 256f], LodLevels.Merge([[64f, 128f], [], [128f, 256f]]));
            Assert.Equal([64f, 128f, 256f], LodLevels.Merge([[64f, 128f, 256f, 512f]]));
        }

        [Fact]
        public void PartsWithoutLevelsStayVisibleAtEveryDistance()
        {
            Assert.Equal(0b1111, LodLevels.Remap(1, [], [64f, 128f, 256f]));
        }

        [Fact]
        public void RemapCoversEveryMergedLevelInsideAPartRange()
        {
            Assert.Equal(0b0011, LodLevels.Remap(0b01, [128f], [64f, 128f, 256f]));
            Assert.Equal(0b1100, LodLevels.Remap(0b10, [128f], [64f, 128f, 256f]));
            Assert.Equal(0b0100, LodLevels.Remap(0b100, [64f, 128f, 256f], [64f, 128f, 256f]));
        }
    }
}
