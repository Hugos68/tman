using System.Collections.Generic;
using Tman.Core.Catalog;
using Tman.Core.Maps.Placements;

namespace Tman.Core.Alterations.Finishes
{
    /// <summary>
    /// Alteration that turns every flag into a finish.
    /// </summary>
    internal sealed class Flags : FinishAlteration
    {
        protected override string DisplayName => "Flags";

        protected override IReadOnlyDictionary<Selector, Item> Replacements => new Dictionary<Selector, Item>
        {
            [Items.Flag8m] = Custom.FinishFlag8m,
            [Items.Flag16m] = Custom.FinishFlag16m,
        };
    }
}
