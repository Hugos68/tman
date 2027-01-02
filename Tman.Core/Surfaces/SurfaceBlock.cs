using Tman.Core.Catalog;

namespace Tman.Core.Surfaces
{
    /// <summary>
    /// A built custom block and its placement record for a source block kind.
    /// </summary>
    internal sealed record SurfaceBlock(Surface Surface, Block Archetype, Block? Owner = null)
    {
        public string Name => Surface.Name + Archetype.Id + Owner?.Id;
    }
}
