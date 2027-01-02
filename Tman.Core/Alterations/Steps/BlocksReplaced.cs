using System;
using Tman.Core.Catalog;
using Tman.Core.Maps;
using Tman.Core.Maps.Placements;

namespace Tman.Core.Alterations.Steps
{
    /// <summary>
    /// Step that replaces placements according to a block-replacement rule.
    /// </summary>
    internal sealed class BlocksReplaced(Func<Block, Block?> replacement) : BlockReplacement<Block>(replacement)
    {
        protected override bool Replace(Map map, AlterationContext context, Placement placement, Block target)
        {
            map.Replace(placement, target);
            return true;
        }
    }
}
