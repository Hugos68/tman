using System;
using System.IO;
using Tman.Interface;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for resolving input and output map path patterns.
    /// </summary>
    public class MapPathsTests
    {
        [Fact]
        public void ASingleInputWritesToTheOutputAsGiven()
        {
            var paths = MapPaths.Resolve(TestServices.TestMap, Path.Combine(Path.GetTempPath(), "Out.Map.Gbx"));
            Assert.Equal([TestServices.TestMap], paths.Inputs);
            Assert.Equal(Path.GetFullPath(Path.Combine(Path.GetTempPath(), "Out.Map.Gbx")), paths.OutputFor("test Wood"));
        }

        [Fact]
        public void AWildcardCannotBeMixedWithALiteralPath()
        {
            var folder = Path.GetDirectoryName(TestServices.TestMap)!;
            Assert.Throws<ArgumentException>(() => MapPaths.Resolve(Path.Combine(folder, "*.Map.Gbx"), Path.Combine(folder, "Out.Map.Gbx")));
            Assert.Throws<ArgumentException>(() => MapPaths.Resolve(TestServices.TestMap, Path.Combine(folder, "*.Map.Gbx")));
        }

        [Fact]
        public void AWildcardOutputIsNamedAfterTheAlteredMap()
        {
            var folder = Path.GetDirectoryName(TestServices.TestMap)!;
            var paths = MapPaths.Resolve(Path.Combine(folder, "*.Map.Gbx"), Path.Combine(folder, "Altered", "*.Map.Gbx"));
            Assert.Contains(TestServices.TestMap, paths.Inputs);
            Assert.Equal(Path.GetFullPath(Path.Combine(folder, "Altered", "test (Wood).Map.Gbx")), paths.OutputFor("test (Wood)"));
        }

        [Fact]
        public void MissingInputsAreRefused()
        {
            Assert.Throws<FileNotFoundException>(() => MapPaths.Resolve(Path.Combine(Path.GetDirectoryName(TestServices.TestMap)!, "Nope.Map.Gbx"), "x.Map.Gbx"));
            Assert.Throws<DirectoryNotFoundException>(() => MapPaths.Resolve(Path.Combine(Path.GetTempPath(), "no-such-folder-tman", "*.Map.Gbx"), "*.Map.Gbx"));
        }

        [Fact]
        public void AFolderTargetNamesEveryOutputAfterItsMap()
        {
            var paths = MapPaths.ForFolder([TestServices.TestMap], Path.Combine(Path.GetTempPath(), "Altered"));
            Assert.Equal(Path.GetFullPath(Path.Combine(Path.GetTempPath(), "Altered", "Fall 2026 - 05 (Wood).Map.Gbx")), paths.OutputFor("Fall 2026 - 05 (Wood)"));
        }
    }
}
