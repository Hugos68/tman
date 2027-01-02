using GBX.NET.Engines.Plug;
using Tman.Core.Catalog;
using Tman.Core.Surfaces;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for the textures, physics and looks each surface applies to decks.
    /// </summary>
    public class SurfaceTargetTests
    {
        [Fact]
        public void EverySurfaceHasARoadAndPlatformTexture()
        {
            foreach (var surface in Surface.All)
            {
                var target = SurfaceTarget.Of(surface);
                Assert.False(string.IsNullOrEmpty(target.Texture(Blocks.RoadTechStraight)));
                Assert.False(string.IsNullOrEmpty(target.Texture(Blocks.PlatformTechBase)));
            }
        }

        [Fact]
        public void NoSurfaceUsesConcretePhysics()
        {
            foreach (var surface in Surface.All)
            {
                Assert.NotEqual(CPlugSurface.MaterialId.Concrete, SurfaceTarget.Of(surface).Physics);
            }
        }

        [Fact]
        public void PlasticAndGrassUseTheirOwnPhysics()
        {
            Assert.Equal(CPlugSurface.MaterialId.Plastic, SurfaceTarget.Of(Surface.Plastic).Physics);
            Assert.Equal(CPlugSurface.MaterialId.Green, SurfaceTarget.Of(Surface.Grass).Physics);
        }

        [Fact]
        public void IceUsesRoadIcePhysics()
        {
            Assert.Equal(CPlugSurface.MaterialId.RoadIce, SurfaceTarget.Of(Surface.Ice).Physics);
        }

        [Fact]
        public void MagnetUsesSuperMagneticPhysics()
        {
            Assert.Equal(CPlugSurface.MaterialId.TechSuperMagnetic, SurfaceTarget.Of(Surface.Magnet).Physics);
        }

        [Fact]
        public void RoadUsesThePlatformTechTexture()
        {
            Assert.Equal(@"Stadium\Media\Material\PlatformTech", SurfaceTarget.Of(Surface.Road).Texture(Blocks.RoadTechStraight));
        }

        [Fact]
        public void IceUsesRoadIceOnRoadsAndPlatformIceElsewhere()
        {
            var target = SurfaceTarget.Of(Surface.Ice);
            Assert.Equal(@"Stadium\Media\Material\RoadIce", target.Texture(Blocks.RoadTechStraight));
            Assert.Equal(@"Stadium\Media\Material\RoadIce", target.Texture(Blocks.RoadDirtStraight));
            Assert.Equal(@"Stadium\Media\Modifier\PlatformIce\PlatformTech", target.Texture(Blocks.PlatformTechBase));
            Assert.Equal(@"Stadium\Media\Modifier\PlatformIce\PlatformTech", target.Texture(Blocks.OpenTechRoadStraight));
        }

        [Fact]
        public void IceTextureSelectionFallsBackToBlockIdsOutsideTheDeckFamilies()
        {
            var target = SurfaceTarget.Of(Surface.Ice);
            Assert.Equal(@"Stadium\Media\Material\RoadIce", target.Texture(Block.Unlisted("RoadWidget")));
            Assert.Equal(@"Stadium\Media\Modifier\PlatformIce\PlatformTech", target.Texture(Block.Unlisted("PlatformWidget")));
            Assert.Equal(@"Stadium\Media\Modifier\PlatformIce\PlatformTech", target.Texture(Block.Unlisted("InflatableTubeStraight")));
        }

        [Fact]
        public void MagnetUsesTheDoomsdayTextureAndLook()
        {
            var target = SurfaceTarget.Of(Surface.Magnet);
            Assert.Equal(@"Stadium\Media\Material_BlockCustom\CustomConcrete", target.Texture(Blocks.RoadTechStraight));
            Assert.Equal([3, 3, 3], target.Look!.Color);
            Assert.Equal(ModelerLook.Doomsday, target.Look);
        }
    }
}
