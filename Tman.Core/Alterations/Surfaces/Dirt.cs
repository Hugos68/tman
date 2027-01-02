using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Surfaces
{
    /// <summary>
    /// Surface alteration that drives all roads and platforms on dirt.
    /// </summary>
    internal sealed class Dirt : SurfaceAlteration
    {
        protected override Surface Surface => Surface.Dirt;
    }
}
