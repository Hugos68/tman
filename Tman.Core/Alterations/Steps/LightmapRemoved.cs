using Tman.Core.Maps;

namespace Tman.Core.Alterations.Steps
{
    /// <summary>
    /// Step that removes the map's baked lightmap so the editor recomputes it.
    /// </summary>
    internal sealed class LightmapRemoved : Alteration
    {
        protected override void Run(Map map, AlterationContext context) => map.RemoveLightmap();
    }
}
