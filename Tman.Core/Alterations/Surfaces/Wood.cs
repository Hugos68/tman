using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Surfaces
{
    /// <summary>
    /// Surface alteration that drives all roads and platforms on wood.
    /// </summary>
    internal sealed class Wood : SurfaceAlteration
    {
        protected override Surface Surface => Surface.Wood;
    }
}
