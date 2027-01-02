using System;
using System.Collections.Generic;
using System.Linq;
using Tman.Core.Maps;
using Tman.Core.Maps.Placements;

namespace Tman.Core.Alterations.Steps
{
    /// <summary>
    /// Shared selection of non-waypoint items that can be replaced by custom resurfaced items.
    /// </summary>
    internal static class ReplaceableItems
    {
        private const float UnitScale = 1;

        private const float ScaleTolerance = 1e-4f;

        public static IReadOnlyList<Placement> NonWaypoint(Map map) =>
            map.Placements.OnlyItems().Where(static placement => !placement.IsWaypoint).ToList();

        public static bool IsDefaultScale(Placement placement) =>
            MathF.Abs(placement.Item!.Scale - UnitScale) < ScaleTolerance;
    }
}
