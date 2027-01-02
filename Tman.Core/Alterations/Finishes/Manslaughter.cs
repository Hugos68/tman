using System.Collections.Generic;
using Tman.Core.Catalog;
using Tman.Core.Maps.Placements;

namespace Tman.Core.Alterations.Finishes
{
    /// <summary>
    /// Alteration that turns every spectator stand into a finish.
    /// </summary>
    internal sealed class Manslaughter : FinishAlteration
    {
        protected override string DisplayName => "Manslaughter";

        protected override IReadOnlyDictionary<Selector, Item> Replacements => new Dictionary<Selector, Item>
        {
            [Blocks.StandCornerIn] = Custom.FinishStandCornerIn,
            [Blocks.StandCornerInOnDecoWall] = Custom.FinishStandCornerIn,
            [Blocks.StandCornerOut] = Custom.FinishStandCornerOut,
            [Blocks.StandCornerOutOnDecoWall] = Custom.FinishStandCornerOut,
            [Blocks.StandDiagIn] = Custom.FinishStandDiagIn,
            [Blocks.StandDiagInOnDecoWall] = Custom.FinishStandDiagIn,
            [Blocks.StandDiagOut] = Custom.FinishStandDiagOut,
            [Blocks.StandDiagOutOnDecoWall] = Custom.FinishStandDiagOut,
            [Blocks.StandStraight] = Custom.FinishStandStraight,
            [Blocks.StandStraightOnDecoWall] = Custom.FinishStandStraight,
        };
    }
}
