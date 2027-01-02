namespace Tman.Core.Surfaces.Building
{
    /// <summary>
    /// Provides the custom surface block matching a block kind and target surface.
    /// </summary>
    internal interface ISurfaceBlocks
    {
        byte[]? Bytes(SurfaceBlockFile file);

        byte[]? CustomItemBytes(SurfaceBlockFile file, byte[] item);
    }
}
