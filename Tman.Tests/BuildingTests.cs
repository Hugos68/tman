using System.Collections.Generic;
using GBX.NET;
using GBX.NET.Engines.Plug;
using Tman.Core.Catalog;
using Tman.Core.Surfaces;
using Tman.Core.Surfaces.Building;
using Tman.Paks;
using Xunit;

namespace Tman.Tests
{
    public class BuildingTests
    {
        [Theory]
        [InlineData("Turbo", CPlugSurface.GameplayId.Turbo)]
        [InlineData("TurboRoadSynthetic", CPlugSurface.GameplayId.Turbo)]
        [InlineData("TurboDirt", CPlugSurface.GameplayId.Turbo)]
        [InlineData("Turbo2Grass", CPlugSurface.GameplayId.Turbo2)]
        [InlineData("TurboRoulettePlastic", CPlugSurface.GameplayId.TurboRoulette)]
        [InlineData("Ice", CPlugSurface.GameplayId.None)]
        public void TheGameplayOfACollisionMaterialIsItsLongestGameplayPrefix(string collisionName, CPlugSurface.GameplayId gameplay)
        {
            Assert.Equal(gameplay, GameMaterials.GameplayOf(collisionName));
        }

        [Fact]
        public void MergedLodDistancesAreTheSortedUnion()
        {
            Assert.Equal([64f, 128f, 256f], LodLevels.Merge([[64f, 128f], [], [128f, 256f]]));
        }

        [Fact]
        public void APartWithoutLevelsStaysVisibleAtEveryDistance()
        {
            Assert.Equal(0b1111, LodLevels.Remap(1, [], [64f, 128f, 256f]));
        }

        [Fact]
        public void APartLevelCoversEveryMergedLevelInsideItsRange()
        {
            Assert.Equal(0b0011, LodLevels.Remap(0b01, [128f], [64f, 128f, 256f]));
            Assert.Equal(0b1100, LodLevels.Remap(0b10, [128f], [64f, 128f, 256f]));
            Assert.Equal(0b0100, LodLevels.Remap(0b100, [64f, 128f, 256f], [64f, 128f, 256f]));
        }

        [Fact]
        public void EverySurfaceHasADeckLinkAndPhysicsForRoadsAndPlatforms()
        {
            var road = DeckFamily.Of(Blocks.RoadTechStraight)!;
            var platform = DeckFamily.Of(Blocks.PlatformTechBase)!;
            var openRoad = DeckFamily.Of(Blocks.OpenTechRoadStraight)!;
            Assert.False(road.IsPlatform);
            Assert.True(platform.IsPlatform);
            Assert.True(openRoad.IsPlatform);
            foreach (var surface in Surface.All)
            {
                foreach (var family in new[] { road, platform })
                {
                    var target = SurfaceTarget.Of(surface, family);
                    Assert.False(string.IsNullOrEmpty(target.Link));
                    Assert.NotEqual(CPlugSurface.MaterialId.Concrete, target.Physics);
                }
            }
            Assert.Equal(CPlugSurface.MaterialId.Plastic, SurfaceTarget.Of(Surface.Plastic, road).Physics);
            Assert.Equal(CPlugSurface.MaterialId.Green, SurfaceTarget.Of(Surface.Grass, platform).Physics);
            Assert.Equal(@"Stadium\Media\Material\PlatformTech", SurfaceTarget.Of(Surface.Road, road).Link);
        }

        [Fact]
        public void MagnetUsesDoomsdayTintForCustomConcrete()
        {
            var family = DeckFamily.Of(Blocks.RoadTechStraight)!;
            var target = SurfaceTarget.Of(Surface.Magnet, family);
            var materials = new MergedMaterials();
            var index = materials.IndexOf(target.Link, target.Physics, CPlugSurface.GameplayId.None, target.Look);
            var instance = materials.ToArray()[index].MaterialUserInst!;
            var tint = Assert.Single(instance.Csts!);

            Assert.Equal(@"Stadium\Media\Material_BlockCustom\CustomConcrete", target.Link);
            Assert.Equal(CPlugSurface.MaterialId.TechSuperMagnetic, target.Physics);
            Assert.Equal(new[] { 3, 3, 3 }, instance.Color);
            Assert.Equal(2, instance.TextureSizeInMeters);
            Assert.Equal(CPlugMaterialUserInst.ETexAddress.Clamp, instance.TilingU);
            Assert.Equal(CPlugMaterialUserInst.ETexAddress.Clamp, instance.TilingV);
            Assert.Equal("TargetColor", tint.U01);
            Assert.Equal("Real", tint.U02);
            Assert.Equal(3, tint.U03);

            Assert.True(target.PlatformDecals);
            var decalIndex = materials.IndexOf("DecalPlatform", CPlugSurface.MaterialId.NotCollidable, CPlugSurface.GameplayId.None, target.DecalLook);
            Assert.Equal(new[] { 255, 255, 255 }, materials.ToArray()[decalIndex].MaterialUserInst!.Color);
        }

        [Fact]
        public void PaintableDecalMaterialIsPreferredToItsPlainOverlayMaterial()
        {
            const string plain = @"Stadium\Media\Material\DecalRoadTech";
            const string painted = @"Stadium\Media\Material\DecalPaintRoadTech";
            const string platform = @"Stadium\Media\Material\DecalPlatformRoadTech";
            var paks = new AvailableMaterials(plain + GameMaterials.Extension, painted + GameMaterials.Extension, platform + GameMaterials.Extension);
            var gameMaterials = new GameMaterials(paks);
            var dressing = new MaterialDressing(paks, gameMaterials, Collections.Stadium, []);

            Assert.Equal(painted, dressing.OverlayTwin(plain));
            Assert.Equal(platform, dressing.OverlayTwin(plain, preferPlatform: true));

            var plainOnlyPaks = new AvailableMaterials(plain + GameMaterials.Extension);
            var plainOnly = new MaterialDressing(plainOnlyPaks, new GameMaterials(plainOnlyPaks), Collections.Stadium, []);
            Assert.Equal(plain, plainOnly.OverlayTwin(plain));
        }

        [Fact]
        public void ModelerTextureProjectionUsesWholeBlockBoundsAndPreservesOtherUvs()
        {
            var look = new ModelerLook(
                3,
                3,
                3,
                2,
                CPlugMaterialUserInst.ETexAddress.Clamp,
                new Vec2(0.2f, 0.8f),
                new Vec2(0.4f, -0.6f));
            var deckLightmapUvs = new[] { new Vec2(0.1f, 0.2f), new Vec2(0.3f, 0.4f) };
            var deck = new CPlugVisualIndexed
            {
                VertexStreams =
                [
                    new CPlugVertexStream
                    {
                        Positions = [new Vec3(2, 0, 2), new Vec3(8, 0, 8)],
                        UVs = new SortedDictionary<int, Vec2[]>
                        {
                            [0] = [new Vec2(0, 0), new Vec2(1, 1)],
                            [1] = deckLightmapUvs
                        }
                    }
                ]
            };
            var blockBounds = new CPlugVisualIndexed
            {
                VertexStreams =
                [
                    new CPlugVertexStream
                    {
                        Positions = [new Vec3(0, 0, 0), new Vec3(10, 0, 10)],
                        UVs = new SortedDictionary<int, Vec2[]> { [0] = [new Vec2(0.5f, 0.5f), new Vec2(0.5f, 0.5f)] }
                    }
                ]
            };

            ModelerUvs.Project([deck], [deck, blockBounds], look);

            var projectedUvs = deck.VertexStreams![0].UVs![0];
            Assert.Equal(0.28f, projectedUvs[0].X, 5);
            Assert.Equal(0.68f, projectedUvs[0].Y, 5);
            Assert.Equal(0.52f, projectedUvs[1].X, 5);
            Assert.Equal(0.32f, projectedUvs[1].Y, 5);
            Assert.Equal(deckLightmapUvs, deck.VertexStreams[0].UVs[1]);
            Assert.Equal(new[] { new Vec2(0.5f, 0.5f), new Vec2(0.5f, 0.5f) }, blockBounds.VertexStreams![0].UVs![0]);
        }

        private sealed class AvailableMaterials(params string[] links) : IPakStore
        {
            private readonly HashSet<string> links = new(links, System.StringComparer.OrdinalIgnoreCase);

            public string Directory => "";

            public IEnumerable<string> Entries => [];

            public string? Resolve(string logical) => links.Contains(logical) ? logical : null;

            public Gbx? Open(string logical) => null;

            public byte[]? ReadDecompressed(string logical) => null;
        }

        [Fact]
        public void IceIsTheBobsleighDeckOnRoadsAndTheIcePlatformOnPlatformsAndOpenRoads()
        {
            Assert.Equal(@"Stadium\Media\Material\RoadIce", SurfaceTarget.Of(Surface.Ice, DeckFamily.Of(Blocks.RoadTechStraight)!).Link);
            Assert.Equal(@"Stadium\Media\Material\RoadIce", SurfaceTarget.Of(Surface.Ice, DeckFamily.Of(Blocks.RoadDirtStraight)!).Link);
            Assert.Equal(@"Stadium\Media\Modifier\PlatformIce\PlatformTech", SurfaceTarget.Of(Surface.Ice, DeckFamily.Of(Blocks.PlatformTechBase)!).Link);
            Assert.Equal(@"Stadium\Media\Modifier\PlatformIce\PlatformTech", SurfaceTarget.Of(Surface.Ice, DeckFamily.Of(Blocks.OpenTechRoadStraight)!).Link);
            Assert.Equal(CPlugSurface.MaterialId.RoadIce, SurfaceTarget.Of(Surface.Ice, DeckFamily.Of(Blocks.PlatformTechBase)!).Physics);
        }
    }
}
