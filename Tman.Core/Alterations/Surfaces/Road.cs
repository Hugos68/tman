using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Surfaces
{
    /// <summary>
    /// Surface alteration that drives all roads and platforms on asphalt.
    /// </summary>
    internal sealed class Road : SurfaceAlteration
    {
        protected override Surface Surface => Surface.Road;
    }
}
