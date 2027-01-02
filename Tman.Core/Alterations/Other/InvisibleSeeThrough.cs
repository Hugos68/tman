using System.Collections.Generic;
using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Other
{
    /// <summary>
    /// Alteration that renders hidden geometry as see-through glass for inspection.
    /// </summary>
    internal sealed class InvisibleSeeThrough : StandardAlteration
    {
        protected override string DisplayName => "Invisible See-Through";

        protected override IEnumerable<Alteration> Steps => Invisible.For(Surface.SeeThrough);
    }
}
