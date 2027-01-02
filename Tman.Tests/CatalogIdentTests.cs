using Tman.Core.Catalog;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for header idents on catalog items.
    /// </summary>
    public class CatalogIdentTests
    {
        [Fact]
        public void GameItemsHaveNoHeaderIdent()
        {
            Assert.Null(Items.Flag16m.Ident);
        }

        [Fact]
        public void CustomItemsCarryTheirHeaderIdent()
        {
            var ident = Custom.CheckpointExpandableBottom.Ident!;
            Assert.Equal(Custom.CheckpointExpandableBottom.Id, ident.Id);
            Assert.Equal("Stadium2020", ident.Collection.ToString());
        }

        [Fact]
        public void CustomItemIdentsNameTheirEnvironment()
        {
            Assert.Equal("BlueBay", Custom.CheckpointExpandableBottomBlueBay.Ident!.Collection.ToString());
        }
    }
}
