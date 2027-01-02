using System.Collections.Generic;
using GBX.NET;

namespace Tman.Core.Surfaces
{
    /// <summary>
    /// The target driving surface (asphalt, dirt, ice, grass, plastic, wood, metal, magnetic metal, tarmac).
    /// </summary>
    internal sealed record Surface(string Name, string PlatformFamily, DifficultyColor? Color = null)
    {
        public static readonly Surface Road = new("Road", "Tech");

        public static readonly Surface Dirt = new("Dirt", "Dirt");

        public static readonly Surface Ice = new("Ice", "Ice");

        public static readonly Surface Grass = new("Grass", "Grass");

        public static readonly Surface Plastic = new("Plastic", "Plastic");

        public static readonly Surface Tarmac = new("Tarmac", "Tarmac");

        public static readonly Surface Wood = new("Wood", "Wood");

        public static readonly Surface Metal = new("Metal", "Metal");


        public static readonly Surface Magnet = new("Magnet", "Magnet", DifficultyColor.Black);

        public static readonly Surface Invisible = new("Invisible", "Invisible");

        public static readonly Surface SeeThrough = new("SeeThrough", "SeeThrough");

        public static readonly IReadOnlyList<Surface> All = [Road, Dirt, Ice, Grass, Plastic, Tarmac, Wood, Metal, Magnet];
    }
}
