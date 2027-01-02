namespace Tman.Core.Catalog
{
    /// <summary>
    /// Catalog record describing a game block's size, footprint, collections, waypoint kind and variants.
    /// </summary>
    internal sealed record Block(string Id, int SizeX, int SizeZ, int[][]? Cells, Collections Collections, Waypoint Waypoint, bool Ground, bool Air, int Variants)
    {
        public Block? Plain => Blocks.PlainOf.TryGetValue(Id, out var plain) ? plain.Block : null;

        public Block? As(Waypoint kind) => kind == Waypoint ? this : Blocks.Families.TryGetValue((Id, kind), out var twin) ? twin : null;

        public BlockVariant Variant(int n) => new(this, n);

        public static Block Unlisted(string id) => new(id, 1, 1, null, Collections.All, Waypoint.None, true, true, 1);
    }
}
