using System.Collections.Generic;
using Tman.Core.Catalog;
using Tman.Core.Maps.Placements;

namespace Tman.Core.Alterations.Finishes
{
    /// <summary>
    /// Alteration that turns every podium into a finish.
    /// </summary>
    internal sealed class Podium : FinishAlteration
    {
        protected override string DisplayName => "Podium";

        protected override IReadOnlyDictionary<Selector, Item> Replacements => new Dictionary<Selector, Item>
        {
            [Items.Podium] = Custom.FinishPodium,
        };
    }
}
