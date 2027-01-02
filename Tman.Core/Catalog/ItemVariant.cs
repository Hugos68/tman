namespace Tman.Core.Catalog
{
    /// <summary>
    /// An item's variant index used as a placement selector.
    /// </summary>
    internal readonly record struct ItemVariant(Item Model, int Variant);
}
