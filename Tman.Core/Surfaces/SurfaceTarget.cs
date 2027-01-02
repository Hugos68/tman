using System;
using System.Collections.Generic;
using GBX.NET.Engines.Plug;
using Tman.Core.Catalog;

namespace Tman.Core.Surfaces
{
    /// <summary>
    /// The materials and textures a surface applies to road-like and platform-like decks.
    /// </summary>
    internal sealed record SurfaceTarget(CPlugSurface.MaterialId Physics, Func<Block, string> Texture, ModelerLook? Look)
    {
        private const string Materials = @"Stadium\Media\Material\";
        private const string CustomMaterials = @"Stadium\Media\Material_BlockCustom\";

        private const string Modifiers = @"Stadium\Media\Modifier\";

        private static readonly Dictionary<Surface, SurfaceTarget> BySurface = new()
        {
            [Surface.Road] = new(CPlugSurface.MaterialId.Asphalt, Fixed(Materials + "PlatformTech"), null),
            [Surface.Dirt] = new(CPlugSurface.MaterialId.Dirt, Fixed(Modifiers + @"PlatformDirt\PlatformTech"), null),
            [Surface.Ice] = new(CPlugSurface.MaterialId.RoadIce, RoadPlatform(Materials + "RoadIce", Modifiers + @"PlatformIce\PlatformTech"), null),
            [Surface.Grass] = new(CPlugSurface.MaterialId.Green, Fixed(Modifiers + @"PlatformGrass\PlatformTech"), null),
            [Surface.Plastic] = new(CPlugSurface.MaterialId.Plastic, Fixed(Modifiers + @"PlatformPlastic\PlatformTech"), null),
            [Surface.Tarmac] = new(CPlugSurface.MaterialId.Tarmac, Fixed(Materials + "RoadVista"), null),
            [Surface.Wood] = new(CPlugSurface.MaterialId.Wood, Fixed(Materials + "ThemeSnowRoad"), null),
            [Surface.Metal] = new(CPlugSurface.MaterialId.Metal, Fixed(Materials + "Structure"), null),
            [Surface.Magnet] = new(CPlugSurface.MaterialId.TechSuperMagnetic, Fixed(CustomMaterials + "CustomConcrete"), ModelerLook.Doomsday)
        };

        public static SurfaceTarget Of(Surface surface) => BySurface[surface];

        private static Func<Block, string> Fixed(string texture) => _ => texture;

        private static Func<Block, string> RoadPlatform(string road, string platform) => block =>
        {
            if (DeckFamily.Of(block) is { } family)
            {
                return family.IsPlatform ? platform : road;
            }
            if (block.Id.Contains("Platform", System.StringComparison.Ordinal))
            {
                return platform;
            }
            if (block.Id.Contains("Road", System.StringComparison.Ordinal))
            {
                return road;
            }
            return platform;
        };
    }
}
