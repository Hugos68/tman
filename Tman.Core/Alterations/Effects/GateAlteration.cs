using System.Collections.Generic;
using GBX.NET;
using Tman.Core.Alterations.Steps.Waypoints;
using Tman.Core.Catalog;

namespace Tman.Core.Alterations.Effects
{
    /// <summary>
    /// Base class for alterations that place the same effect gate at starts and checkpoints.
    /// </summary>
    internal abstract class GateAlteration : StandardAlteration
    {
        protected abstract Block Gate { get; }

        protected sealed override IEnumerable<Alteration> Steps =>
        [
            new StartEffect(Gate, Vec3.Zero),
            new CheckpointEffect(Gate, Vec3.Zero)
        ];
    }
}
