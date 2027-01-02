using Tman.Core.Maps;

namespace Tman.Core.Alterations.Steps
{
    /// <summary>
    /// Step that removes the map's author time and medal validation.
    /// </summary>
    internal sealed class ValidationRemoved : Alteration
    {
        protected override void Run(Map map, AlterationContext context) => map.RemoveValidation();
    }
}
