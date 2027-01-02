using Tman.Generator;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for turning game identifiers into valid, unique C# field names.
    /// </summary>
    public class GeneratedIdentifierTests
    {
        [Fact]
        public void InvalidCharactersBecomeUnderscores()
        {
            var identifiers = new Identifiers();
            Assert.Equal("Gate_Special_Turbo", identifiers.For("Gate-Special Turbo"));
        }

        [Fact]
        public void LeadingDigitsArePrefixed()
        {
            var identifiers = new Identifiers();
            Assert.Equal("_12Road", identifiers.For("12Road"));
        }

        [Fact]
        public void KeywordsAreSuffixedWithAnUnderscore()
        {
            var identifiers = new Identifiers();
            Assert.Equal("class_", identifiers.For("class"));
        }

        [Fact]
        public void CollisionsAreNumberedFromTwo()
        {
            var identifiers = new Identifiers();
            Assert.Equal("Gate_Special_Turbo", identifiers.For("Gate-Special Turbo"));
            Assert.Equal("Gate_Special_Turbo_2", identifiers.For("Gate.Special.Turbo"));
        }

        [Fact]
        public void OfRemembersThePreferredNameForAnId()
        {
            var identifiers = new Identifiers();
            identifiers.For("Gate-Special Turbo", "SpecialGate");
            Assert.Equal("SpecialGate", identifiers.Of("Gate-Special Turbo"));
        }
    }
}
