using GBX.NET.Engines.Plug;
using Tman.Core.Surfaces.Building;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for reading gameplay ids from the game's collision material names.
    /// </summary>
    public class GameMaterialsTests
    {
        [Theory]
        [InlineData("Turbo", CPlugSurface.GameplayId.Turbo)]
        [InlineData("TurboRoadSynthetic", CPlugSurface.GameplayId.Turbo)]
        [InlineData("TurboDirt", CPlugSurface.GameplayId.Turbo)]
        [InlineData("Turbo2Grass", CPlugSurface.GameplayId.Turbo2)]
        [InlineData("TurboRoulettePlastic", CPlugSurface.GameplayId.TurboRoulette)]
        [InlineData("Ice", CPlugSurface.GameplayId.None)]
        public void GameplayOfPicksTheLongestMatchingPrefix(string collisionName, CPlugSurface.GameplayId gameplay)
        {
            Assert.Equal(gameplay, GameMaterials.GameplayOf(collisionName));
        }

        [Fact]
        public void GameplayCollisionLinksAreRecognised()
        {
            Assert.True(GameMaterials.IsGameplayCollision(@"Effects\Media\Material\CollisionTurbo"));
            Assert.False(GameMaterials.IsGameplayCollision(@"Stadium\Media\Material\RoadTech"));
        }

        [Fact]
        public void GameplayOfCollisionStripsTheCollisionPrefix()
        {
            Assert.Equal(CPlugSurface.GameplayId.Turbo, GameMaterials.GameplayOfCollision(@"Effects\Media\Material\CollisionTurboRoadSynthetic"));
        }
    }
}
