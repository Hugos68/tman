using System;
using System.Collections.Generic;
using GBX.NET;
using Tman.Paks;

namespace Tman.Tests.Fakes
{
    /// <summary>
    /// Fake pak store with no files for alterations that do not need the game's paks.
    /// </summary>
    internal sealed class NoPaks : IPakStore
    {
        public string Directory => throw Touched();

        public IEnumerable<string> Entries => throw Touched();

        public string? Resolve(string logical) => throw Touched();

        public Gbx? Open(string logical) => throw Touched();

        public byte[]? ReadDecompressed(string logical) => throw Touched();

        private static InvalidOperationException Touched() => new("The test reached for the game's paks");
    }
}
