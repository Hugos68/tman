using System.IO;
using Tman.Core.Catalog;
using Tman.Core.Surfaces;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for the naming convention of built surface block files and records.
    /// </summary>
    public class SurfaceBlockNamingTests
    {
        private static SurfaceBlockFile StadiumGround => new(new SurfaceBlock(Surface.Plastic, Blocks.RoadTechStart), true, 0, 0, Collections.Stadium);

        private static SurfaceBlockFile VistaAir => new(new SurfaceBlock(Surface.Plastic, Blocks.RoadTechStart), false, 1, 0, Collections.RedIsland);

        [Fact]
        public void StadiumGroundFilesHaveNoEnvironmentSuffix()
        {
            Assert.Equal("PlasticRoadTechStart_0.Block.Gbx", StadiumGround.FileName);
        }

        [Fact]
        public void VistaFilesCarryTheEnvironmentSuffix()
        {
            Assert.Equal("PlasticRoadTechStart_1001000RedIsland.Block.Gbx", VistaAir.FileName);
        }

        [Theory]
        [InlineData(true, 0, 0)]
        [InlineData(true, 1, 1000)]
        [InlineData(false, 0, 1000000)]
        [InlineData(false, 1, 1001000)]
        [InlineData(false, 3, 1003000)]
        public void BlockKeysFollowTheGamesDecimalGroups(bool ground, int additionalVariant, int key)
        {
            Assert.Equal(key, SurfaceBlockKey.Of(ground, additionalVariant));
        }

        [Fact]
        public void GroundAndAirFilesUseTheirOwnFolder()
        {
            Assert.Equal(@"tman\Plastic\Ground\PlasticRoadTechStart_0.Block.Gbx", StadiumGround.Ident);
            Assert.Equal(@"tman\Plastic\Air\PlasticRoadTechStart_1001000RedIsland.Block.Gbx", VistaAir.Ident);
        }

        [Fact]
        public void ItemFilesUseTheItemsFolderAndExtension()
        {
            var file = new SurfaceBlockFile(new SurfaceBlock(Surface.Invisible, Blocks.RoadTechStart), true, 0, 0, Collections.Stadium, Item: true);
            Assert.Equal("InvisibleRoadTechStart_0.Item.Gbx", file.FileName);
            Assert.Equal(@"tman\Invisible\Items\InvisibleRoadTechStart_0.Item.Gbx", file.Ident);
        }

        [Fact]
        public void InvisibleSurfaceFilesUseTheItemExtension()
        {
            var file = new SurfaceBlockFile(new SurfaceBlock(Surface.SeeThrough, Blocks.RoadTechStart), true, 0, 0, Collections.Stadium);
            Assert.True(file.Invisible);
            Assert.EndsWith(".Item.Gbx", file.FileName);
        }

        [Fact]
        public void RecordNamesAppendTheCustomBlockSuffix()
        {
            Assert.Equal(@"tman\Plastic\Ground\PlasticRoadTechStart_0.Block.Gbx_CustomBlock", StadiumGround.RecordName);
        }

        [Fact]
        public void EmbeddedEntriesUseForwardSlashesAndTheBlocksRoot()
        {
            Assert.Equal("Blocks/tman/Plastic/Ground/PlasticRoadTechStart_0.Block.Gbx", StadiumGround.EmbeddedEntry);
            Assert.Equal("Items/tman/Invisible/Items/InvisibleRoadTechStart_0.Item.Gbx",
                new SurfaceBlockFile(new SurfaceBlock(Surface.Invisible, Blocks.RoadTechStart), true, 0, 0, Collections.Stadium, Item: true).EmbeddedEntry);
        }

        [Fact]
        public void CachePathsUseTheSurfaceAndFolder()
        {
            Assert.Equal(Path.Combine("Plastic", "Air", "PlasticRoadTechStart_1001000RedIsland.Block.Gbx"), VistaAir.CachePath);
        }
    }
}
