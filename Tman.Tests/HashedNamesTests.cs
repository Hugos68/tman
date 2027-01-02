using System.Linq;
using Tman.Paks;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for the game's hashed pak entry names and their candidate paths.
    /// </summary>
    public class HashedNamesTests
    {
        private const string MaterialPath = @"Stadium\Media\Material\RoadTech.Material.Gbx";

        [Fact]
        public void HashIsTheLengthPrefixedNibbleSwappedMd5OfTheLowercaseSuffix()
        {
            Assert.Equal("C2A5D56AF69B4F5A8F5B4C515F5C826372", HashedNames.Hash(MaterialPath));
        }

        [Fact]
        public void CandidatesTryThePlainPathThenEveryHashSuffix()
        {
            var candidates = HashedNames.Candidates(MaterialPath).ToList();
            Assert.Equal(MaterialPath, candidates[0]);
            Assert.Equal(@"Stadium\Media\Material\" + HashedNames.Hash(@"RoadTech.Material.Gbx"), candidates[1]);
            Assert.Equal(@"Stadium\Media\" + HashedNames.Hash(@"Material\RoadTech.Material.Gbx"), candidates[2]);
            Assert.Equal(@"Stadium\" + HashedNames.Hash(@"Media\Material\RoadTech.Material.Gbx"), candidates[3]);
            Assert.Equal(HashedNames.Hash(MaterialPath), candidates[4]);
        }
    }
}
