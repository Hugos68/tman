using Tman.Core.Maps;

namespace Tman.Core.Alterations.Steps
{
    /// <summary>
    /// Step that removes baked clip blocks from the map.
    /// </summary>
    internal sealed class BakedClipsRemoved : Alteration
    {
        protected override void Run(Map map, AlterationContext context) => map.RemoveBakedClips();
    }
}
