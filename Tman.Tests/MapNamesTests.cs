using Tman.Interface;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for deformatting a map's display name and deriving a safe file name.
    /// </summary>
    public class MapNamesTests
    {
        [Fact]
        public void ColorCodesAreRemoved()
        {
            Assert.Equal("Fall 2026 - 01 Wood", MapNames.Deformat("$f00Fall $o2026$z - 01 Wood"));
        }

        [Fact]
        public void EscapedDollarSignsBecomeOneDollarSign()
        {
            Assert.Equal("$100", MapNames.Deformat("$$100"));
        }

        [Fact]
        public void LinkStylesAreRemovedAlongWithTheirTarget()
        {
            Assert.Equal("Linked map", MapNames.Deformat("$l[https://example.com]Linked$l map"));
        }

        [Theory]
        [InlineData("A/B:C*D?E\"F<G>H|I", "A_B_C_D_E_F_G_H_I")]
        [InlineData("  trailing. ", "trailing")]
        [InlineData("$fff", "_")]
        public void FileNamesReplaceInvalidCharactersAndTrimEdges(string mapName, string fileName)
        {
            Assert.Equal(fileName, MapNames.FileName(mapName));
        }
    }
}
