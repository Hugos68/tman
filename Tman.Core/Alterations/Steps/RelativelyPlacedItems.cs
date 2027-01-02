using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Tman.Core.Catalog;
using Tman.Core.Maps;
using Tman.Core.Maps.Placements;

namespace Tman.Core.Alterations.Steps
{
    /// <summary>
    /// Step that places an item relative to each placement matching a selector.
    /// </summary>
    internal sealed class RelativelyPlacedItems(IReadOnlyDictionary<Selector, Item> replacements, Func<Placement, bool> filter) : Alteration
    {
        protected override void Run(Map map, AlterationContext context)
        {
            foreach (var (selector, item) in replacements)
            {
                var sources = map.Of(selector).Where(filter).ToList();
                if (sources.Count == 0)
                {
                    continue;
                }
                context.Embed(map, item);
                foreach (var source in sources)
                {
                    map.PlaceRelative(source, item);
                }
                context.Logger.LogInformation("{Item} placed on {Count} placements", item.Id, sources.Count);
            }
        }
    }
}
