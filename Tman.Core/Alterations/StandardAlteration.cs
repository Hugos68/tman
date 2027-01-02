using System.Collections.Generic;
using Tman.Core.Alterations.Steps;

namespace Tman.Core.Alterations
{
    /// <summary>
    /// Base class for user-facing alterations: strips validation and lightmap, runs steps, appends the alteration name.
    /// </summary>
    internal abstract class StandardAlteration : Alteration
    {
        protected abstract string DisplayName { get; }

        protected virtual IEnumerable<Alteration> Steps => [];

        protected sealed override IEnumerable<Alteration> PreappliedAlterations =>
            [new ValidationRemoved(), new LightmapRemoved(), .. Steps, new MapNameEdited(name => $"{name} ({DisplayName})")];
    }
}
