using System.Collections.Generic;
using GBX.NET.Engines.Plug;

namespace Tman.Core.Surfaces
{
    internal sealed record SurfaceTarget(string Link, CPlugSurface.MaterialId Physics, ModelerLook? Look)
    {
        private const string Materials = @"Stadium\Media\Material\";
        private const string CustomMaterials = @"Stadium\Media\Material_BlockCustom\";

        private const string Modifiers = @"Stadium\Media\Modifier\";

        private sealed record Looks(string Road, string Platform, CPlugSurface.MaterialId Physics, ModelerLook? Look)
        {
            public Looks(string both, CPlugSurface.MaterialId physics) : this(both, both, physics, null) { }

            public Looks(string road, string platform, CPlugSurface.MaterialId physics) : this(road, platform, physics, null) { }

            public Looks(string both, CPlugSurface.MaterialId physics, ModelerLook look) : this(both, both, physics, look) { }
        }

        private static readonly Dictionary<Surface, Looks> BySurface = new()
        {
            [Surface.Road] = new(Materials + "PlatformTech", CPlugSurface.MaterialId.Asphalt),
            [Surface.Dirt] = new(Modifiers + @"PlatformDirt\PlatformTech", CPlugSurface.MaterialId.Dirt),
            [Surface.Ice] = new(Materials + "RoadIce", Modifiers + @"PlatformIce\PlatformTech", CPlugSurface.MaterialId.RoadIce),
            [Surface.Grass] = new(Modifiers + @"PlatformGrass\PlatformTech", CPlugSurface.MaterialId.Green),
            [Surface.Plastic] = new(Modifiers + @"PlatformPlastic\PlatformTech", CPlugSurface.MaterialId.Plastic),
            [Surface.Tarmac] = new(Materials + "RoadVista", CPlugSurface.MaterialId.Tarmac),
            [Surface.Wood] = new(Materials + "ThemeSnowRoad", CPlugSurface.MaterialId.Wood),
            [Surface.Metal] = new(Materials + "Structure", CPlugSurface.MaterialId.Metal),
            [Surface.Magnet] = new(CustomMaterials + "CustomConcrete", CPlugSurface.MaterialId.TechSuperMagnetic, ModelerLook.Doomsday)
        };

        public static SurfaceTarget OfItem(Surface surface)
        {
            var looks = BySurface[surface];
            return new SurfaceTarget(looks.Platform, looks.Physics, looks.Look);
        }

        public static SurfaceTarget Of(Surface surface, DeckFamily family)
        {
            var looks = BySurface[surface];
            return new SurfaceTarget(family.IsPlatform ? looks.Platform : looks.Road, looks.Physics, looks.Look);
        }
    }
}
