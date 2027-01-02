using System.Collections.Generic;
using GBX.NET;
using Tman.Core.Alterations.Steps.Waypoints;
using Tman.Core.Catalog;

namespace Tman.Core.Alterations.Effects
{
    /// <summary>
    /// Alteration that places turbo and no-engine gates at the start and checkpoints.
    /// </summary>
    internal sealed class Freewheel : StandardAlteration
    {
        private static readonly Vec3 TurboOffset = new(0, 0, 2);

        private static readonly Vec3 StartNoEngineOffset = new(0, 0, 4);

        // Stacked gates must not overlap vertically, or only the lowest one triggers.
        private static readonly Vec3 CheckpointNoEngineOffset = new(0, 0, -2);

        protected override string DisplayName => "Freewheel";

        protected override IEnumerable<Alteration> Steps =>
        [
            new StartEffect(Blocks.GateSpecialTurbo, TurboOffset),
            new StartEffect(Blocks.GateSpecialNoEngine, StartNoEngineOffset),
            new CheckpointEffect(Blocks.GateSpecialNoEngine, CheckpointNoEngineOffset),
            new CheckpointEffect(Blocks.GateSpecialTurbo, TurboOffset),
            new CheckpointEffect(Blocks.GateSpecialNoEngine, StartNoEngineOffset)
        ];
    }
}
