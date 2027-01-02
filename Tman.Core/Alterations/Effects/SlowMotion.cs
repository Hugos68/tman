using Tman.Core.Catalog;

namespace Tman.Core.Alterations.Effects
{
    /// <summary>
    /// Alteration that places slow-motion gates at the start and checkpoints.
    /// </summary>
    internal sealed class SlowMotion : GateAlteration
    {
        protected override string DisplayName => "SlowMotion";

        protected override Block Gate => Blocks.GateSpecialSlowMotion;
    }
}
