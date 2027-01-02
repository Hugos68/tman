using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Surfaces
{
    /// <summary>
    /// Surface alteration that drives all roads and platforms on tarmac.
    /// </summary>
    internal sealed class Tarmac : SurfaceAlteration
    {
        protected override Surface Surface => Surface.Tarmac;
    }
}
