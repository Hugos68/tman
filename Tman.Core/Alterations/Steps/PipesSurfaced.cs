using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using Tman.Core.Catalog;
using Tman.Core.Maps;
using Tman.Core.Maps.Placements;
using Tman.Core.Surfaces;

namespace Tman.Core.Alterations.Steps
{
    internal sealed class PipesSurfaced(Surface surface) : Alteration
    {
        private const float ScaleTolerance = 1e-4f;

        protected override void Run(Map map, AlterationContext context)
        {
            var pipes = map.Placements.OnlyItems().Where(placement => !placement.IsWaypoint && IsPipe(placement.Id)).ToList();
            var replaced = pipes.Count(placement => MathF.Abs(placement.Item!.Scale - 1) < ScaleTolerance && context.Replace(map, placement, new SurfaceBlock(surface, Block.Unlisted(placement.Id))));
            context.Logger.LogInformation("{Step}: {Replaced} of {Pipes} pipes resurfaced", GetType().Name, replaced, pipes.Count);
        }

        // Game items only: a custom item's id starts with its folder. Light and support tubes are scenery.
        private static bool IsPipe(string id) =>
            id.StartsWith("InflatableTube", StringComparison.Ordinal)
            || id.StartsWith("InflatableMat", StringComparison.Ordinal) && id.Contains("ToTube", StringComparison.Ordinal);
    }
}
