using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using Tman.Core.Catalog;
using Tman.Core.Maps;
using Tman.Core.Maps.Placements;
using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Steps
{
    /// <summary>
    /// Step that places custom surface items relative to matching blocks.
    /// </summary>
    internal sealed class SurfaceItemsPlaced(Func<Block, SurfaceBlock?> replacement) : Alteration
    {
        protected override void Run(Map map, AlterationContext context)
        {
            var items = ReplaceableItems.NonWaypoint(map);
            var replaced = items.Count(placement =>
                replacement(Block.Unlisted(placement.Id)) is { } target
                && ReplaceableItems.IsDefaultScale(placement)
                && context.Replace(map, placement, target));
            context.Logger.LogInformation("{Step}: {Replaced} of {Items} items resurfaced", GetType().Name, replaced, items.Count);
        }
    }
}
