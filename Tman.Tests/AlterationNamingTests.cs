using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Tman.Core.Alterations;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for the convention that alteration class names are the CLI names.
    /// </summary>
    public class AlterationNamingTests
    {
        [Fact]
        public void CliNamesAreTheConcreteAlterationClassNames()
        {
            Assert.Equal(
                AlterationPipeline.AlterationTypes.Select(type => type.Name).Order(StringComparer.Ordinal),
                AlterationPipeline.Names.Order(StringComparer.Ordinal));
        }

        [Fact]
        public void CliNamesAreUniqueIgnoringCase()
        {
            var names = AlterationPipeline.Names.ToList();
            Assert.Equal(names.Count, names.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        }

        [Fact]
        public void StepsAreNotExposedAsCliNames()
        {
            var names = AlterationPipeline.Names.ToList();
            Assert.DoesNotContain("BlocksReplaced", names);
            Assert.DoesNotContain("ValidationRemoved", names);
            Assert.Contains("Wood", names);
            Assert.Contains("FloorFinish", names);
        }

        [Fact]
        public void EveryAlterationLivesInAFolderMatchingItsNamespace()
        {
            var root = Path.Combine(TestServices.RepositoryRoot(), "Tman.Core", "Alterations");
            foreach (var type in AlterationPipeline.AlterationTypes)
            {
                var family = type.Namespace!.Split('.').Last();
                var expected = Path.Combine(root, family, type.Name + ".cs");
                Assert.True(File.Exists(expected), $"Expected {type.Name} in the {family} folder");
            }
        }

        [Fact]
        public void CatalogListsEachAlterationUnderItsFamilyFolder()
        {
            var catalog = AlterationPipeline.Catalog.ToList();
            var families = AlterationPipeline.AlterationTypes.ToDictionary(type => type.Name, type => type.Namespace!.Split('.').Last());
            Assert.Equal(catalog.Count, families.Count);
            Assert.All(catalog, info => Assert.Equal(families[info.Name], info.Family));
            Assert.Equal(catalog.OrderBy(info => info.Family, StringComparer.Ordinal).ThenBy(info => info.Name, StringComparer.Ordinal), catalog);
        }

        [Fact]
        public void EveryAlterationDeclaresItsDisplayName()
        {
            var displayName = typeof(StandardAlteration).GetProperty("DisplayName", BindingFlags.Instance | BindingFlags.NonPublic)!;
            foreach (var type in AlterationPipeline.AlterationTypes)
            {
                var instance = Activator.CreateInstance(type, nonPublic: true);
                var name = displayName.GetValue(instance) as string;
                Assert.False(string.IsNullOrWhiteSpace(name), $"{type.Name} has no DisplayName");
            }
        }
    }
}
