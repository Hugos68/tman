namespace Tman.Core.Catalog
{
    /// <summary>
    /// A block's ground/air state combined with its additional variant index.
    /// </summary>
    internal readonly record struct BlockVariant(Block Model, int Variant);
}
