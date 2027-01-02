using GBX.NET.Engines.Plug;
using Tman.Core.Catalog;
using Tman.Core.Surfaces;
using Tman.Core.Surfaces.Building;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for the user material instances produced for surface looks.
    /// </summary>
    public class MergedMaterialsTests
    {
        [Fact]
        public void AModelerLookWritesTheTargetColorConstant()
        {
            var instance = MagnetInstance();
            var tint = Assert.Single(instance.Csts!);
            Assert.Equal("TargetColor", tint.Name);
            Assert.Equal("Real", tint.Type);
            Assert.Equal(3, tint.ValueCount);
            Assert.Equal([3, 3, 3], instance.CstValues!);
        }

        [Fact]
        public void AModelerLookClampsTheTextureAndItsSize()
        {
            var instance = MagnetInstance();
            Assert.Equal(2, instance.TextureSizeInMeters);
            Assert.Equal(CPlugMaterialUserInst.ETexAddress.Clamp, instance.TilingU);
            Assert.Equal(CPlugMaterialUserInst.ETexAddress.Clamp, instance.TilingV);
        }

        [Fact]
        public void MaterialsWithoutALookHaveNoConstants()
        {
            var materials = new MergedMaterials();
            var index = materials.IndexOf(@"Stadium\Media\Material\PlatformTech", CPlugSurface.MaterialId.Asphalt, CPlugSurface.GameplayId.None);
            var instance = materials.ToArray()[index].MaterialUserInst!;
            Assert.Empty(instance.Csts!);
            Assert.Empty(instance.CstValues!);
        }

        private static CPlugMaterialUserInst MagnetInstance()
        {
            var target = SurfaceTarget.Of(Surface.Magnet);
            var texture = target.Texture(Blocks.RoadTechStraight);
            var materials = new MergedMaterials();
            var index = materials.IndexOf(texture, target.Physics, CPlugSurface.GameplayId.None, target.Look);
            return materials.ToArray()[index].MaterialUserInst!;
        }
    }
}
