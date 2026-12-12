using System;
using System.Collections.Generic;
using System.Linq;
using Tman.Core.Catalog;
using Tman.Paks;

namespace Tman.Core.Surfaces
{
    internal sealed record DeckFamily(string Prefix, IReadOnlySet<string> DeckMaterials, Surface? NativeSurface)
    {
        private const string Materials = @"Stadium\Media\Material\";

        private const string StructureBeam = "Structure";

        private const string StructureMaterial = Materials + "Structure";

        private const string StructureClipMaterial = Materials + "TechnicsTrims";

        private const string StructureBeamPrefabPath = @"\Media\Prefab\Structure\Support";

        private const int StructureClipVariant = 1;

        private const string RoadTech = Materials + "RoadTech";

        private const string RoadDirt = Materials + "RoadDirt";

        private const string RoadDirtFullColorize = Materials + "RoadDirtFullColorize";

        private const string RoadIce = Materials + "RoadIce";

        private const string RoadBump = Materials + "RoadBump";

        private const string PlatformTech = Materials + "PlatformTech";

        private const string SnowRoad = Materials + "ThemeSnowRoad";

        private const string SnowRoadBorder = Materials + "ThemeSnowRoadBorder";

        private const string OpenBorders = Materials + "OpenTechBorders";

        private const string Pillar = "Pillar";

        private const string On = "On";

        public static readonly IReadOnlyList<DeckFamily> All =
        [
            new(StructureBeam, Decks(StructureMaterial), null),
            new("RoadTechToRoadBump", Decks(RoadTech, RoadBump), null),
            new("RoadTechToRoadDirt", Decks(RoadTech, RoadDirt), null),
            new("RoadTechToRoadIce", Decks(RoadTech, RoadIce), null),
            new("RoadTechToThemeSnowRoad", Decks(RoadTech, SnowRoad, SnowRoadBorder), null),
            new("RoadTech", Decks(RoadTech, SnowRoad, SnowRoadBorder), Surface.Road),
            new("RoadDirt", Decks(RoadDirt), Surface.Dirt),
            new("RoadIce", Decks(RoadIce), Surface.Ice),
            new("RoadBump", Decks(RoadBump), null),
            new("SnowRoad", Decks(SnowRoad, SnowRoadBorder), Surface.Wood),
            new("RallyRoadDirt", Decks(RoadDirt), Surface.Dirt),
            new("RallyCastleRoad", Decks(RoadDirt, RoadDirtFullColorize), Surface.Dirt),
            new("ToRoadDirt", Decks(RoadDirt), Surface.Dirt),
            new("TrackWallToRoadTech", Decks(RoadTech), Surface.Road),
            new("OpenTech", Decks(PlatformTech), Surface.Road),
            new("OpenDirt", Decks(PlatformTech), Surface.Dirt),
            new("OpenGrass", Decks(PlatformTech), Surface.Grass),
            new("OpenIce", Decks(PlatformTech), Surface.Ice),
            new("PlatformTech", Decks(PlatformTech), Surface.Road),
            new("PlatformDirt", Decks(PlatformTech), Surface.Dirt),
            new("PlatformIce", Decks(PlatformTech), Surface.Ice),
            new("PlatformGrass", Decks(PlatformTech), Surface.Grass),
            new("PlatformPlastic", Decks(PlatformTech), Surface.Plastic),
        ];

        public static DeckFamily? Of(Block block) => block.Id.Contains(Pillar, StringComparison.Ordinal)
            ? null
            : All.Where(family => block.Id.StartsWith(family.Prefix, StringComparison.Ordinal)).OrderByDescending(family => family.Prefix.Length).FirstOrDefault();

        public bool IsPlatform => DeckMaterials.Contains(PlatformTech);

        public bool IsDeck(string link) => DeckMaterials.Contains(link) || AllDeckMaterials.Value.Contains(link);

        public bool IsDeck(string link, int additionalVariant, string? sourcePath = null) =>
            IsDeck(link) ||
            Prefix == StructureBeam &&
            string.Equals(link, StructureClipMaterial, StringComparison.OrdinalIgnoreCase) &&
            (additionalVariant == StructureClipVariant || sourcePath?.Contains(StructureBeamPrefabPath, StringComparison.OrdinalIgnoreCase) == true);

        public static bool IsOpenBorder(string link) => string.Equals(link, OpenBorders, StringComparison.OrdinalIgnoreCase);

        public static string OpenBorderOf(string deck) => PakPath.Join(PakPath.Folder(deck), PakPath.Name(OpenBorders));

        private static readonly Lazy<IReadOnlySet<string>> AllDeckMaterials = new(() => Decks([.. All.Where(family => family.Prefix != StructureBeam).SelectMany(family => family.DeckMaterials)]));

        public string? DeckOverlay(string link)
        {
            var name = PakPath.Name(link);
            foreach (var deck in DeckMaterials)
            {
                var suffix = On + PakPath.Name(deck);
                if (name.EndsWith(suffix, StringComparison.Ordinal) && name.Length > suffix.Length)
                {
                    return PakPath.Join(PakPath.Folder(link), name[..^suffix.Length]);
                }
            }
            return null;
        }

        private static IReadOnlySet<string> Decks(params string[] links) => new HashSet<string>(links, StringComparer.OrdinalIgnoreCase);
    }
}
