using Tman.Core.Catalog;

namespace Tman.Core.Alterations.Effects
{
    /// <summary>
    /// Alteration that places no-steering gates at the start and checkpoints.
    /// </summary>
    internal sealed class NoSteer : GateAlteration
    {
        protected override string DisplayName => "NoSteer";

        protected override Block Gate => Blocks.GateSpecialNoSteering;
    }
}
