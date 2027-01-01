using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using Tman.Core.Catalog;
using Tman.Core.Maps;
using Tman.Core.Maps.Placements;
using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Steps
{
    internal sealed class SurfaceItemsPlaced(Func<Block, SurfaceBlock?> replacement) : Alteration
    {
        private const float ScaleTolerance = 1e-4f;

        protected override void Run(Map map, AlterationContext context)
        {
            var items = map.Placements.OnlyItems().Where(placement => !placement.IsWaypoint).ToList();
            var replaced = items.Count(placement =>
                replacement(Block.Unlisted(placement.Id)) is { } target
                && MathF.Abs(placement.Item!.Scale - 1) < ScaleTolerance
                && context.Replace(map, placement, target));
            context.Logger.LogInformation("{Step}: {Replaced} of {Items} items resurfaced", GetType().Name, replaced, items.Count);
        }
    }
}
