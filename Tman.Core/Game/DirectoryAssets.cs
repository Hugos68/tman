using System.IO;

namespace Tman.Core.Game
{
    /// <summary>
    /// Reads shipped asset files from a directory on disk.
    /// </summary>
    public sealed class DirectoryAssets(string root) : IAssets
    {
        public Stream Open(string path) => File.OpenRead(Path.Combine(root, path.Replace('/', Path.DirectorySeparatorChar)));
    }
}
