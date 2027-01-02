using System.Collections.Generic;
using System.Linq;
using Tman.Core.Catalog;
using Tman.Paks;

namespace Tman.Core.Surfaces
{
    /// <summary>
    /// Rules mapping game blocks and items to custom surface blocks and items.
    /// </summary>
    internal static class SurfaceRules
    {
        /// <summary>
        /// Rule describing which custom item replaces a given game item for a surface.
        /// </summary>
        private sealed record ItemTarget(string Prefix, IReadOnlyList<Surface> Surfaces, string? MustContain = null, IReadOnlyList<string>? VisualOnlyMaterials = null)
        {
            public bool Matches(Block block, Surface surface) =>
                Surfaces.Contains(surface)
                && block.Id.StartsWith(Prefix, System.StringComparison.Ordinal)
                && (MustContain is null || block.Id.Contains(MustContain, System.StringComparison.Ordinal));

            public bool IncludesVisualOnlyMaterial(string link) =>
                VisualOnlyMaterials?.Contains(PakPath.Name(link), System.StringComparer.OrdinalIgnoreCase) == true;
        }

        private static readonly ItemTarget[] ItemTargets =
        [
            new("InflatableTube", Surface.All, VisualOnlyMaterials: ["ItemInflatableTube"]),
            new("InflatableMat", Surface.All, "ToTube")
        ];

        public static Block? PlainOfPenalty(Block block) => Blocks.PlainOfPenalty.GetValueOrDefault(block.Id);

        public static bool ShouldSurfaceItem(bool hasCollision, bool gameplayCollision, bool drivable) =>
            hasCollision && (gameplayCollision || drivable);

        public static bool ShouldSurfaceVisualOnlyMaterial(Block block, Surface surface, string link) =>
            ItemTargets.Any(target => target.Matches(block, surface) && target.IncludesVisualOnlyMaterial(link));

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
