using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Tman.Generator;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for the XML documentation convention on C# types.
    /// </summary>
    public class XmlDocumentationTests
    {
        private static readonly Regex TypeDeclaration = new(
            @"^\s*(?:(?:public|internal|private|protected|static|sealed|abstract|partial|readonly|new)\s+)*(?:class|record|struct|interface|enum)\s+\w+",
            RegexOptions.Compiled);

        private static readonly string[] Projects = ["Tman.Core", "Tman.Cli", "Tman.Gui", "Tman.Interface", "Tman.Paks", "Tman.Generator", "Tman.Tests"];

        [Fact]
        public void EveryTypeDeclaresAnXmlSummary()
        {
            var root = TestServices.RepositoryRoot();
            var undocumented = new List<string>();
            foreach (var project in Projects)
            {
                foreach (var file in Directory.EnumerateFiles(Path.Combine(root, project), "*.cs", SearchOption.AllDirectories))
                {
                    if (file.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"))
                    {
                        continue;
                    }
                    var lines = File.ReadAllLines(file);
                    for (var i = 0; i < lines.Length; i++)
                    {
                        if (TypeDeclaration.IsMatch(lines[i]) && !lines.Skip(Math.Max(0, i - 4)).Take(4).Any(line => line.Contains("/// <summary>", StringComparison.Ordinal)))
                        {
                            undocumented.Add($"{Path.GetRelativePath(root, file)}:{i + 1} {lines[i].Trim()}");
                        }
                    }
                }
            }
            Assert.Empty(undocumented);
        }

        [Fact]
        public void GeneratedCatalogClassesEmitXmlSummaries()
        {
            var emptyBlocks = new SortedDictionary<string, BlockRow>();
            var emptyBlockTables = new BlockTables([], [], [], []);
            var emptyItemTables = new ItemTables([], [], []);
            Assert.Contains("/// <summary>", Emitter.Blocks(emptyBlocks, emptyBlockTables));
            Assert.Contains("/// <summary>", Emitter.Items("Items", [], emptyItemTables));
            Assert.Contains("/// <summary>", Emitter.Items("Custom", [], emptyItemTables));
        }
    }
}
