using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Surfaces
{
    /// <summary>
    /// Surface alteration that drives all roads and platforms on grass.
    /// </summary>
    internal sealed class Grass : SurfaceAlteration
    {
        protected override Surface Surface => Surface.Grass;
    }
}
