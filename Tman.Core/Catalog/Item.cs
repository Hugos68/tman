using GBX.NET;

namespace Tman.Core.Catalog
{
    /// <summary>
    /// Catalog record describing a game or custom item's id, collections, waypoint kind, size and variants.
    /// </summary>
    internal sealed record Item(string Id, string Author, string? Path, Collections Collections, Waypoint Waypoint, int Variants, Vec3 Size, Ident? Ident)
    {
        public Item? As(Waypoint kind) => kind == Waypoint ? this : Items.Families.TryGetValue((Id, kind), out var twin) ? twin : null;

        public ItemVariant Variant(int n) => new(this, n);
    }
}
