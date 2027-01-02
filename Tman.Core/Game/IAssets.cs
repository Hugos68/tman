using System.IO;

namespace Tman.Core.Game
{
    /// <summary>
    /// Reads asset files shipped with tman.
    /// </summary>
    public interface IAssets
    {
        Stream Open(string path);
    }
}
