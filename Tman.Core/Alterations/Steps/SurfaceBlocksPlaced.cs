using System;
using Tman.Core.Catalog;
using Tman.Core.Maps;
using Tman.Core.Maps.Placements;
using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Steps
{
    internal sealed class SurfaceBlocksPlaced(Func<Block, SurfaceBlock?> replacement) : BlockReplacement<SurfaceBlock>(replacement)
    {
        protected override bool Replace(Map map, AlterationContext context, Placement placement, SurfaceBlock target)
        {
            if (!context.Replace(map, placement, target))
            {
                return false;
            }
            if (target.Surface.Color is { } color && placement.Block is { } block)
            {
                block.Color = color;
            }
            return true;
        }
    }
}
