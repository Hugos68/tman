using Tman.Core.Catalog;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for the game's numeric environment collection ids.
    /// </summary>
    public class CollectionIdsTests
    {
        [Fact]
        public void StadiumHasCollectionNumberTwentySix()
        {
            Assert.Equal(26, CollectionIds.Of(Collections.Stadium).Number);
        }

        [Fact]
        public void RedIslandHasCollectionNumberSixteen()
        {
            Assert.Equal(16, CollectionIds.Of(Collections.RedIsland).Number);
        }

        [Fact]
        public void BlueBayHasCollectionNumberTwentyEight()
        {
            Assert.Equal(28, CollectionIds.Of(Collections.BlueBay).Number);
        }
    }
}
