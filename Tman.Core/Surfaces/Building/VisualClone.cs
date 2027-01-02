using System.Collections.Generic;
using System.Linq;
using GBX.NET.Engines.MwFoundations;
using GBX.NET.Engines.Plug;

namespace Tman.Core.Surfaces.Building
{
    /// <summary>
    /// Clones a GBX.NET visual while setting aside members that cannot be deep cloned.
    /// </summary>
    internal static class VisualClone
    {
        // GBX.NET 2.5.3 cannot deep clone CPlugVisual.TexCoords or SkinData, so both are set aside while cloning.
        // This changes the source for a moment, which is safe under the build lock in CachedSurfaceBlocks.
        public static T CloneWithVisuals<T>(this T node) where T : CMwNod
        {
            var sources = Visuals(node).Distinct().ToList();
            var saved = sources.Select(visual => (visual.TexCoords, visual.SkinData)).ToList();
            try
            {
                foreach (var visual in sources)
                {
                    visual.TexCoords = [];
                    visual.SkinData = null;
                }
                var clone = (T)node.DeepClone();
                foreach (var (visual, (texCoords, skin)) in Visuals(clone).Distinct().Zip(saved))
                {
                    visual.TexCoords = Copy(texCoords);
                    visual.SkinData = skin;
                }
                return clone;
            }
            finally
            {
                foreach (var (visual, (texCoords, skin)) in sources.Zip(saved))
                {
                    visual.TexCoords = texCoords;
                    visual.SkinData = skin;
                }
            }
        }

        private static CPlugVisual.TexCoordSet[] Copy(CPlugVisual.TexCoordSet[] sets) =>
            [.. sets.Select(set => new CPlugVisual.TexCoordSet { Version = set.Version, Flags = set.Flags, TexCoords = [.. set.TexCoords] })];

        private static IEnumerable<CPlugVisual> Visuals(CMwNod? node) => node switch
        {
            CPlugVisual visual => [visual],
            CPlugSolid2Model solid => (solid.Visuals ?? []).OfType<CPlugVisual>(),
            _ => []
        };
    }
}
