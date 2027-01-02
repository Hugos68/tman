using System.Collections.Generic;
using Tman.Core.Alterations.Steps;

namespace Tman.Core.Alterations.Checkpoints
{
    /// <summary>
    /// Alteration that removes every checkpoint from the map.
    /// </summary>
    internal sealed class Checkpointless : StandardAlteration
    {

        protected override string DisplayName => "Checkpointless";

        protected override IEnumerable<Alteration> Steps =>
        [
            new PlacementsRemoved(placement => placement.IsCheckpoint)
        ];
    }
}
