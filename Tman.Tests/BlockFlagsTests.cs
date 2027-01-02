using Tman.Core.Catalog;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for decoding the game's block variant flags.
    /// </summary>
    public class BlockFlagsTests
    {
        [Theory]
        [InlineData(0x00000000, 0)]
        [InlineData(0x00001000, 0)]
        [InlineData(0x00400003, 3)]
        [InlineData(0x0FE0003F, 63)]
        public void BaseVariantIsTheLowSixBits(int flags, int variant)
        {
            Assert.Equal(variant, BlockFlags.BaseVariant(flags));
        }

        [Theory]
        [InlineData(0x00000000, 0)]
        [InlineData(0x00200000, 1)]
        [InlineData(0x00400003, 2)]
        [InlineData(0x0FE0003F, 127)]
        public void AdditionalVariantIsInBitsTwentyOneToTwentySeven(int flags, int variant)
        {
            Assert.Equal(variant, BlockFlags.AdditionalVariant(flags));
        }

        [Theory]
        [InlineData(0x00001000, 0)]
        [InlineData(0x00200000, 64)]
        [InlineData(0x00400003, 131)]
        [InlineData(0x0FE0003F, 8191)]
        public void CombinedVariantAddsSixtyFourPerAdditionalVariant(int flags, int variant)
        {
            Assert.Equal(variant, BlockFlags.CombinedVariant(flags));
        }
    }
}
