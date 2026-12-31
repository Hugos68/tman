using System;
using System.Linq;
using GBX.NET;
using Microsoft.Extensions.DependencyInjection;
using Tman.Core.Alterations;
using Tman.Core.Maps.Placements;
using Tman.Core.Surfaces;
using Tman.Core.Surfaces.Building;
using Tman.Tests.Fakes;
using Xunit;

namespace Tman.Tests
{
    public class PipelineTests
    {
        [Fact]
        public void EveryAlterationResolvesFromTheContainer()
        {
            using var services = TestServices.Build();
            foreach (var type in AlterationPipeline.AlterationTypes)
            {
                Assert.IsType(type, services.GetRequiredService(type));
            }
        }

        [Fact]
        public void AlterationNamesAreUniqueIgnoringCaseAndNameNoStep()
        {
            var names = AlterationPipeline.Names.ToList();
            Assert.Equal(names.Count, names.Distinct(StringComparer.OrdinalIgnoreCase).Count());
            Assert.Contains("Wood", names);
            Assert.Contains("FloorFinish", names);
            Assert.DoesNotContain("BlocksReplaced", names);
            Assert.DoesNotContain("ValidationRemoved", names);
        }

        [Fact]
        public void AnUnknownAlterationIsRefused()
        {
            using var services = TestServices.Build();
            var pipeline = services.GetRequiredService<AlterationPipeline>();
            Assert.Throws<ArgumentException>(() => pipeline.Apply("Nope", TestServices.LoadTestMap()));
        }

        [Fact]
        public void AnEffectAlterationRunsWithoutThePaks()
        {
            using var services = TestServices.Build();
            var map = TestServices.LoadTestMap();
            var name = map.Name;
            services.GetRequiredService<AlterationPipeline>().Apply("freewheel", map);
            Assert.Equal($"{name} (Freewheel)", map.Name);
        }

        [Fact]
        public void ASurfaceAlterationEmbedsOneBlockPerKindAndRenamesEveryRoadPlacement()
        {
            var blocks = new FixedSurfaceBlocks();
            using var services = TestServices.Build(services => services.AddSingleton<ISurfaceBlocks>(blocks));
            var map = TestServices.LoadTestMap();
            services.GetRequiredService<AlterationPipeline>().Apply("Wood", map);
            var files = blocks.Requested.Distinct().ToList();
            Assert.NotEmpty(files);
            Assert.All(files, file => Assert.Equal("Wood", file.Block.Surface.Name));
            var renamed = map.Placements.OnlyBlocks().Count(placement => placement.Id.EndsWith("_CustomBlock", StringComparison.Ordinal));
            Assert.Equal(blocks.Requested.Count, renamed);
            Assert.Equal(files.Select(file => file.EmbeddedEntry).Order().ToList(), map.EmbeddedFiles.Where(entry => entry.StartsWith("Blocks/tman/", StringComparison.Ordinal)).Order().ToList());
        }

        [Theory]
        [InlineData("Magnet", DifficultyColor.Black)]
        [InlineData("Wood", DifficultyColor.Red)]
        public void SurfacePaletteIsAppliedOnlyWhenConfigured(string alterationName, DifficultyColor expected)
        {
            var blocks = new FixedSurfaceBlocks();
            using var services = TestServices.Build(services => services.AddSingleton<ISurfaceBlocks>(blocks));
            var map = TestServices.LoadTestMap();
            foreach (var placement in map.Placements.OnlyBlocks())
            {
                placement.Block!.Color = DifficultyColor.Red;
            }

            services.GetRequiredService<AlterationPipeline>().Apply(alterationName, map);

            var replacements = map.Placements.OnlyBlocks()
                .Where(placement => placement.Id.EndsWith("_CustomBlock", StringComparison.Ordinal))
                .ToList();
            Assert.NotEmpty(replacements);
            Assert.All(replacements, placement => Assert.Equal(expected, placement.Block!.Color));
        }

        [Fact]
        public void InvisibleSeeThroughEmbedsTheSameItemsAsInvisibleButSeeThrough()
        {
            var hidden = new FixedSurfaceBlocks();
            using (var services = TestServices.Build(services => services.AddSingleton<ISurfaceBlocks>(hidden)))
            {
                services.GetRequiredService<AlterationPipeline>().Apply("Invisible", TestServices.LoadTestMap());
            }
            var shown = new FixedSurfaceBlocks();
            using var seeThrough = TestServices.Build(services => services.AddSingleton<ISurfaceBlocks>(shown));
            var map = TestServices.LoadTestMap();
            seeThrough.GetRequiredService<AlterationPipeline>().Apply("InvisibleSeeThrough", map);
            Assert.Equal(hidden.Requested.Select(file => (file.Block.Surface == Surface.Invisible ? Surface.SeeThrough : file.Block.Surface, file.Block.Archetype.Id)), shown.Requested.Select(file => (file.Block.Surface, file.Block.Archetype.Id)));
            Assert.Contains(shown.Requested, file => file.Block.Surface == Surface.SeeThrough);
            Assert.All(shown.Requested.Where(file => file.Block.Surface == Surface.SeeThrough), file => Assert.True(file.Invisible));
            Assert.EndsWith("(Invisible See-Through)", map.Name);
        }

        [Fact]
        public void PodiumReverseLeavesAMapWithoutAPodiumAlone()
        {
            using var services = TestServices.Build();
            var map = TestServices.LoadTestMap();
            var starts = map.Placements.Where(placement => placement.IsStart).Select(placement => placement.Id).ToList();
            services.GetRequiredService<AlterationPipeline>().Apply("PodiumReverse", map);
            Assert.Equal(starts, map.Placements.Where(placement => placement.IsStart).Select(placement => placement.Id).ToList());
            Assert.EndsWith("(Podium Reverse)", map.Name);
        }
    }
}
