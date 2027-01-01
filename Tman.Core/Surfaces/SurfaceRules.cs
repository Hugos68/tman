using System.Collections.Generic;
using System.Linq;
using Tman.Core.Catalog;

namespace Tman.Core.Surfaces
{
    internal static class SurfaceRules
    {
        private sealed record ItemTarget(string Prefix, IReadOnlyList<Surface> Surfaces, string? MustContain = null)
        {
            public bool Matches(Block block, Surface surface) =>
                Surfaces.Contains(surface)
                && block.Id.StartsWith(Prefix, System.StringComparison.Ordinal)
                && (MustContain is null || block.Id.Contains(MustContain, System.StringComparison.Ordinal));
        }

        private static readonly ItemTarget[] ItemTargets =
        [
            new("InflatableTube", Surface.All),
            new("InflatableMat", Surface.All, "ToTube")
        ];

        public static Block? PlainOfPenalty(Block block) => Blocks.PlainOfPenalty.GetValueOrDefault(block.Id);

        public static bool ShouldSurfaceItem(bool gameplayCollision, bool drivable) => gameplayCollision || drivable;

        public static SurfaceBlock? SurfaceItemOf(Block block, Surface surface) =>
            ItemTargets.Any(target => target.Matches(block, surface)) ? new SurfaceBlock(surface, block) : null;

        public static Block? PlatformTwin(Block block, Surface surface) =>
            Blocks.PlatformFamilyOf.TryGetValue(block.Id, out var family) && family != surface.PlatformFamily && Surface.All.Any(other => other.PlatformFamily == family)
                ? Blocks.PlatformTwins.GetValueOrDefault((block.Id, surface.PlatformFamily))
                : null;

        public static SurfaceBlock? SurfaceBlockOf(Block block, Surface surface) =>
            DeckFamily.Of(block) is { } family && family.NativeSurface != surface ? new SurfaceBlock(surface, block) : null;
    }
}
