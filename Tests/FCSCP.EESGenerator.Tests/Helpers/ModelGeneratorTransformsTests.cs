using System.Collections.Generic;
using FCSCP.EESGenerator.Helpers;
using Xunit;

namespace FCSCP.EESGenerator.Tests.Helpers
{
    public class ModelGeneratorTransformsTests
    {
        [Fact]
        public void GetUniqueName_WhenNameIsUnused_ReturnsBaseName()
        {
            var usedNames = new HashSet<string>();

            var result = ModelGeneratorTransforms.GetUniqueName("Filter", usedNames);

            Assert.Equal("Filter", result);
            Assert.Contains("Filter", usedNames);
        }

        [Fact]
        public void GetUniqueName_WhenNameAlreadyUsed_AppendsIncrementingSuffix()
        {
            var usedNames = new HashSet<string>
            {
                "Filter",
                "Filter_1"
            };

            var result = ModelGeneratorTransforms.GetUniqueName("Filter", usedNames);

            Assert.Equal("Filter_2", result);
            Assert.Contains("Filter_2", usedNames);
        }

        [Fact]
        public void ToValidIdentifier_RemovesInvalidCharactersAndPascalCases()
        {
            var result = ModelGeneratorTransforms.ToValidIdentifier(" pupil-premium (%) ");

            Assert.Equal("PupilPremium", result);
        }

        [Fact]
        public void ToValidIdentifier_WhenStartingWithDigit_PrefixesUnderscore()
        {
            var result = ModelGeneratorTransforms.ToValidIdentifier("123 total");

            Assert.Equal("_123Total", result);
        }

        [Fact]
        public void ToValidIdentifier_WhenNoValidCharacters_ReturnsValue()
        {
            var result = ModelGeneratorTransforms.ToValidIdentifier("!@#$");

            Assert.Equal("Value", result);
        }

        [Fact]
        public void EscapeString_EscapesBackslashesAndQuotes()
        {
            var result = ModelGeneratorTransforms.EscapeString("C:\\data\\\"file\"");

            Assert.Equal("C:\\\\data\\\\\\\"file\\\"", result);
        }
    }
}
