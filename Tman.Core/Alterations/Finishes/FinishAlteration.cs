using System;
using System.Collections.Generic;
using Tman.Core.Alterations.Steps;
using Tman.Core.Alterations.Steps.Waypoints;
using Tman.Core.Catalog;
using Tman.Core.Maps.Placements;

namespace Tman.Core.Alterations.Finishes
{
    /// <summary>
    /// Base class for alterations that replace the map's finish with finish items placed on other blocks or items.
    /// </summary>
    internal abstract class FinishAlteration : StandardAlteration
    {
        private static readonly IReadOnlyDictionary<Selector, Item> NoReplacements = new Dictionary<Selector, Item>();

        protected virtual IReadOnlyDictionary<Selector, Item> Replacements => NoReplacements;

        protected virtual Func<Placement, bool> Filter => static _ => true;

        protected sealed override IEnumerable<Alteration> Steps =>
        [
            new PlacementsRemoved(static placement => placement.IsFinish),
            new CheckpointsCleaned(),
            .. ExtraSteps
        ];

        protected virtual IEnumerable<Alteration> ExtraSteps =>
            Replacements.Count == 0 ? [] : [new RelativelyPlacedItems(Replacements, Filter)];
    }
}
