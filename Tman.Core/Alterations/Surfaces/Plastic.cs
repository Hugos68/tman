using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Surfaces
{
    /// <summary>
    /// Surface alteration that drives all roads and platforms on plastic.
    /// </summary>
    internal sealed class Plastic : SurfaceAlteration
    {
        protected override Surface Surface => Surface.Plastic;
    }
}
