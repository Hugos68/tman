using System;
using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Tman.Core;
using Tman.Core.Alterations;
using Tman.Core.Game;
using Tman.Core.Maps;
using Tman.Core.Surfaces.Building;
using Tman.Paks;

namespace Tman.Tests
{
    /// <summary>
    /// Service container setup shared by the test suite.
    /// </summary>
    internal static class TestServices
    {
        public static readonly string TestMap = Path.Combine(AppContext.BaseDirectory, "Maps", "Test.Map.Gbx");

        public static ServiceProvider Build()
        {
            return new ServiceCollection()
                .AddLogging()
                .AddSingleton<IPakStore, Fakes.NoPaks>()
                .AddSingleton<IAssets>(new DirectoryAssets(AppContext.BaseDirectory))
                .AddSingleton<IBlockCache, MemoryBlockCache>()
                .AddTman()
                .BuildServiceProvider();
        }

        public static Map LoadTestMap() => Map.Load(TestMap);

        public static string RepositoryRoot()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Tman.sln")))
            {
                directory = directory.Parent;
            }
            return directory?.FullName ?? throw new DirectoryNotFoundException("Tman.sln not found above the test output");
        }

        public static AlterationContext Context(ServiceProvider services) =>
            new(services.GetRequiredService<IAssets>(),
                services.GetRequiredService<ISurfaceBlocks>(),
                services.GetRequiredService<ILoggerFactory>().CreateLogger("Tests"));
    }
}
