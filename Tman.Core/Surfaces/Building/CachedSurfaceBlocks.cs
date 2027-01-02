using System.Threading;
using Microsoft.Extensions.Logging;

namespace Tman.Core.Surfaces.Building
{
    /// <summary>
    /// Serves built surface blocks from a cache, building missing ones under a lock.
    /// </summary>
    internal sealed class CachedSurfaceBlocks(IBlockCache cache, SurfaceBlockBuilder builder, ILogger<CachedSurfaceBlocks> logger) : ISurfaceBlocks
    {
        private readonly Lock building = new();

        public byte[]? Bytes(SurfaceBlockFile file)
        {
            lock (building)
            {
                if (cache.Read(file.CachePath) is { } cached)
                {
                    logger.LogDebug("{Block} from the cache", file.Name);
                    return cached;
                }
                var bytes = builder.Build(file);
                if (bytes is { Length: > 0 })
                {
                    cache.Write(file.CachePath, bytes);
                }
                return bytes;
            }
        }

        public byte[]? CustomItemBytes(SurfaceBlockFile file, byte[] item)
        {
            lock (building)
            {
                return builder.BuildCustomItem(file, item);
            }
        }
    }
}
