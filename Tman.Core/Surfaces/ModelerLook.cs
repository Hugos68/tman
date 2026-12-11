using GBX.NET;
using GBX.NET.Engines.Plug;

namespace Tman.Core.Surfaces
{
    internal sealed record ModelerLook(int Red, int Green, int Blue, float TextureSizeInMeters, CPlugMaterialUserInst.ETexAddress Tiling, Vec2 UvOrigin, Vec2 UvSpan)
    {
        // A single sample avoids the stains in the concrete texture.
        public static readonly ModelerLook Doomsday = new(
            3,
            3,
            3,
            2,
            CPlugMaterialUserInst.ETexAddress.Clamp,
            new Vec2(0.5f, 0.73955572f),
            Vec2.Zero);

        public static readonly ModelerLook WhiteDecal = new(
            255,
            255,
            255,
            1,
            CPlugMaterialUserInst.ETexAddress.Wrap,
            Vec2.Zero,
            Vec2.Zero);

        public int[] Color => [Red, Green, Blue];
    }
}
