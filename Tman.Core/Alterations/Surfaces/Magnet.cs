using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Surfaces
{
    /// <summary>
    /// Surface alteration that drives all roads and platforms on magnetic metal.
    /// </summary>
    internal sealed class Magnet : SurfaceAlteration
    {
        protected override Surface Surface => Surface.Magnet;
    }
}
