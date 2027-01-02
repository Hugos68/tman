using Tman.Paks;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for splitting and joining logical pak paths.
    /// </summary>
    public class PakPathTests
    {
        private const string Path = @"Stadium\Media\Material\RoadTech";

        [Fact]
        public void NameTakesTheSegmentAfterTheLastSeparator()
        {
            Assert.Equal("RoadTech", PakPath.Name(Path));
        }

        [Fact]
        public void FolderDropsTheLastSegment()
        {
            Assert.Equal(@"Stadium\Media\Material", PakPath.Folder(Path));
            Assert.Equal("", PakPath.Folder("RoadTech"));
        }

        [Fact]
        public void EnvironmentIsTheSegmentBeforeTheFirstSeparator()
        {
            Assert.Equal("Stadium", PakPath.Environment(Path));
            Assert.Equal("", PakPath.Environment("RoadTech"));
        }

        [Fact]
        public void JoinSkipsTheSeparatorForAnEmptyFolder()
        {
            Assert.Equal(Path, PakPath.Join(@"Stadium\Media\Material", "RoadTech"));
            Assert.Equal("RoadTech", PakPath.Join("", "RoadTech"));
        }
    }
}
