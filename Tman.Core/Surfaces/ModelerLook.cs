using GBX.NET.Engines.Plug;

namespace Tman.Core.Surfaces
{
    internal sealed record ModelerLook(int Red, int Green, int Blue, float TextureSizeInMeters, CPlugMaterialUserInst.ETexAddress Tiling)
    {
        public static readonly ModelerLook Doomsday = new(3, 3, 3, 2, CPlugMaterialUserInst.ETexAddress.Clamp);

        public int[] Color => [Red, Green, Blue];
    }
}
