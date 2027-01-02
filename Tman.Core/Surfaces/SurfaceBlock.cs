using Tman.Core.Catalog;

namespace Tman.Core.Surfaces
{
    internal sealed record SurfaceBlock(Surface Surface, Block Archetype, Block? Owner = null)
    {
        public string Name => Surface.Name + Archetype.Id + Owner?.Id;

        // A clip block baked into the map. Like the invisible ones, it is rebuilt as an item in the same spot.
        public bool Clip { get; init; }
    }
}
