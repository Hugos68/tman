using System;
using System.IO;
using System.Text;
using GBX.NET;
using GBX.NET.Engines.Game;
using Tman.Core.Maps;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for removing validation times and lightmap data from a map.
    /// </summary>
    public class ValidationRemovalTests
    {
        [Fact]
        public void ValidationRemovalClearsTheXmlHeaderAttributes()
        {
            var path = CopyWithValidationSet();
            try
            {
                var map = Map.Load(path);
                map.RemoveValidation();
                map.Save(path);
                var xml = Gbx.ParseNode<CGameCtnChallenge>(path).Xml!;
                Assert.Contains("validated=\"0\"", xml);
                Assert.Contains(""""bronze="-1" silver="-1" gold="-1" authortime="-1"""", xml);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void ValidationRemovalClearsTheAuthorAndMedalTimes()
        {
            var path = CopyWithValidationSet();
            try
            {
                var map = Map.Load(path);
                map.RemoveValidation();
                map.Save(path);
                var challenge = Gbx.ParseNode<CGameCtnChallenge>(path);
                Assert.Null(challenge.AuthorTime);
                Assert.Null(challenge.GoldTime);
                Assert.Null(challenge.SilverTime);
                Assert.Null(challenge.BronzeTime);
                Assert.Null(challenge.ChallengeParameters?.RaceValidateGhost);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void LightmapRemovalClearsAllLightmapData()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".Map.Gbx");
            try
            {
                var map = Map.Load(TestServices.TestMap);
                map.RemoveLightmap();
                map.Save(path);
                var challenge = Gbx.ParseNode<CGameCtnChallenge>(path);
                Assert.False(challenge.HasLightmaps);
                Assert.Null(challenge.LightmapCache);
                Assert.Null(challenge.LightmapFrames);
                Assert.Null(challenge.LightmapCacheSmall);
                Assert.Null(challenge.LightmapCacheData);
            }
            finally
            {
                File.Delete(path);
            }
        }

        // Equal-length byte replacements keep the GBX header's recorded length intact.
        private static string CopyWithValidationSet()
        {
            var bytes = File.ReadAllBytes(TestServices.TestMap);
            Replace(ref bytes, "validated=\"0\"", "validated=\"1\"");
            Replace(ref bytes, "bronze=\"-1\"", "bronze=\"12\"");
            Replace(ref bytes, "silver=\"-1\"", "silver=\"23\"");
            Replace(ref bytes, "gold=\"-1\"", "gold=\"34\"");
            Replace(ref bytes, "authortime=\"-1\"", "authortime=\"45\"");
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".Map.Gbx");
            File.WriteAllBytes(path, bytes);
            return path;
        }

        private static void Replace(ref byte[] bytes, string oldText, string newText)
        {
            var oldBytes = Encoding.UTF8.GetBytes(oldText);
            var newBytes = Encoding.UTF8.GetBytes(newText);
            Assert.Equal(oldBytes.Length, newBytes.Length);
            var at = bytes.AsSpan().IndexOf(oldBytes);
            Assert.True(at >= 0, $"Missing {oldText} in the test map's XML header");
            newBytes.CopyTo(bytes.AsSpan(at));
        }
    }
}
