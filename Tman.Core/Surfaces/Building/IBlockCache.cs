namespace Tman.Core.Surfaces.Building
{
    /// <summary>
    /// Reads and writes cached surface block bytes.
    /// </summary>
    public interface IBlockCache
    {
        byte[]? Read(string key);

        void Write(string key, byte[] bytes);
    }
}
