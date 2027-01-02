using System.Collections.Generic;
using Tman.Core.Alterations.Steps.Waypoints;

namespace Tman.Core.Alterations.Checkpoints
{
    /// <summary>
    /// Alteration that replaces each checkpoint with the plain block it was built from.
    /// </summary>
    internal sealed class StraightToTheFinish : StandardAlteration
    {
        protected override string DisplayName => "Straight to the Finish";

        protected override IEnumerable<Alteration> Steps =>
        [
            new CheckpointsCleaned()
        ];
    }
}
