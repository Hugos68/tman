using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Surfaces
{
    /// <summary>
    /// Surface alteration that drives all roads and platforms on ice.
    /// </summary>
    internal sealed class Ice : SurfaceAlteration
    {
        protected override Surface Surface => Surface.Ice;
    }
}
