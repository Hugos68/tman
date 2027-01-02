using System;
using System.Collections.Generic;
using System.Linq;
using GBX.NET;
using GBX.NET.Engines.Plug;

namespace Tman.Core.Surfaces.Building
{
    /// <summary>
    /// Computes the UV layout used by the game's modeler items.
    /// </summary>
    internal static class ModelerUvs
    {
        private const int TextureSet = 0;

        public static void Project(IEnumerable<CPlugVisual3D> decks, IReadOnlyList<CPlugVisual3D> block, ModelerLook look)
        {
            var points = block.SelectMany(visual => visual.VertexStreams![0].Positions!).ToList();
            if (points.Count == 0)
            {
                throw new InvalidOperationException("Cannot project the modeler texture onto a block with no vertices.");
            }

            var min = new Vec2(points.Min(point => point.X), points.Min(point => point.Z));
            var size = new Vec2(points.Max(point => point.X) - min.X, points.Max(point => point.Z) - min.Y);
            if (size.X <= 0 || size.Y <= 0)
            {
                throw new InvalidOperationException("Cannot project the modeler texture onto a block with zero XZ extent.");
            }

            foreach (var visual in decks)
            {
                foreach (var stream in visual.VertexStreams ?? [])
                {
                    if (stream.Positions is not { } positions || stream.UVs is not { } uvs || !uvs.ContainsKey(TextureSet))
                    {
                        continue;
                    }

                    uvs[TextureSet] = [.. positions.Select(position => new Vec2(
                        look.UvOrigin.X + (position.X - min.X) / size.X * look.UvSpan.X,
                        look.UvOrigin.Y + (position.Z - min.Y) / size.Y * look.UvSpan.Y))];
                }
            }
        }
    }
}
