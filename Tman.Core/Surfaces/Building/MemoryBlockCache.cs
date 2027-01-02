using System;
using System.Collections.Generic;

namespace Tman.Core.Surfaces.Building
{
    /// <summary>
    /// In-memory block cache for runs that keep nothing on disk.
    /// </summary>
    public sealed class MemoryBlockCache : IBlockCache
    {
        private readonly Dictionary<string, byte[]> blocks = new(StringComparer.Ordinal);

        public byte[]? Read(string key) => blocks.GetValueOrDefault(key);

        public void Write(string key, byte[] bytes) => blocks[key] = bytes;
    }
}
