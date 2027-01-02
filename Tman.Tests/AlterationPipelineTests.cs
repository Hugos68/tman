using System;
using Microsoft.Extensions.DependencyInjection;
using Tman.Core.Alterations;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for resolving alterations through the service container.
    /// </summary>
    public class AlterationPipelineTests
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
        public void AnUnknownAlterationIsRefused()
        {
            using var services = TestServices.Build();
            var pipeline = services.GetRequiredService<AlterationPipeline>();
            var exception = Assert.Throws<ArgumentException>(() => pipeline.Apply("Nope", TestServices.LoadTestMap()));
            Assert.Contains("Unknown alteration: Nope", exception.Message);
        }
    }
}
