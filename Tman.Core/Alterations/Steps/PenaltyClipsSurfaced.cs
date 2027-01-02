using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Tman.Core.Catalog;
using Tman.Core.Maps;
using Tman.Core.Maps.Placements;
using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Steps
{
    /// <summary>The road around a penalty patch is made of clip blocks baked into the map, not of the block itself.</summary>
    internal sealed class PenaltyClipsSurfaced(Surface surface) : Alteration
    {
        private const string Penalty = "Penalty";

        // A clip sits in the cell of its block or right beside it.
        private const int Reach = 3;

        protected override void Run(Map map, AlterationContext context)
        {
            var clips = map.Baked.Where(placement => placement.Id.Contains(Penalty, StringComparison.Ordinal)).ToList();
            var blocks = map.Placements.OnlyBlocks()
                .Where(placement => !placement.IsFree && placement.BlockModel is not null && placement.Id.Contains(Penalty, StringComparison.Ordinal))
                .ToList();
            var replaced = clips.Count(placement => placement.BlockModel is { } model
                && SurfaceRules.SurfaceBlockOf(model, surface) is { } target
                && context.Replace(map, placement, target with { Clip = true, Owner = Owner(placement, blocks) }));
            if (replaced > 0)
            {
                map.RemoveBakedClips();
            }
            context.Logger.LogInformation("{Step}: {Replaced} of {Clips} penalty clips resurfaced", GetType().Name, replaced, clips.Count);
        }

        private static Block? Owner(Placement clip, IReadOnlyList<Placement> blocks) =>
            blocks.Where(block => Distance(block, clip) <= Reach).OrderBy(block => Distance(block, clip)).FirstOrDefault()?.BlockModel;

        private static int Distance(Placement a, Placement b) =>
            Math.Abs(a.Cell.X - b.Cell.X) + Math.Abs(a.Cell.Y - b.Cell.Y) + Math.Abs(a.Cell.Z - b.Cell.Z);
    }
}
