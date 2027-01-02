using System.Collections.Generic;
namespace Tman.Core.Catalog
{
    /// <summary>
    /// Helpers that resolve an item's variants and environment-specific custom item.
    /// </summary>
    internal static class ItemExtensions
    {
        public static Item For(this Item item, Collections collection) => Custom.Skinned.GetValueOrDefault((item.Id, collection)) ?? item;
    }
}
