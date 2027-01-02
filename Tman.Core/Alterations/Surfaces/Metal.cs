using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Surfaces
{
    /// <summary>
    /// Surface alteration that drives all roads and platforms on metal.
    /// </summary>
    internal sealed class Metal : SurfaceAlteration
    {
        protected override Surface Surface => Surface.Metal;
    }
}
