using SAPPub.Core.Extensions;

namespace SAPPub.Core.Tests.Extensions;

public class DoubleExtensionsTests
{
    [Theory]
    [InlineData(85, 1, "85.0")]
    [InlineData(84.5, 1, "84.5")]
    [InlineData(0, 1, "0.0")]
    [InlineData(100, 1, "100.0")]
    [InlineData(85, 2, "85.00")]
    [InlineData(85, 0, "85")]
    public void ToDisplayString_WithDecimalPlaces_PadsToFixedDecimalPlaces(double value, int decimalPlaces, string expected)
    {
        Assert.Equal(expected, value.ToDisplayString(decimalPlaces));
    }

    [Theory]
    [InlineData(85, "85")]
    [InlineData(85.5, "85.5")]
    public void ToDisplayString_WithoutDecimalPlaces_ReturnsStringRepresentation(double value, string expected)
    {
        Assert.Equal(expected, value.ToDisplayString());
    }

    [Theory]
    [InlineData(85, null, "85%")]
    [InlineData(85.5, null, "85.5%")]
    [InlineData(85, 1, "85.0%")]
    [InlineData(85.5, 1, "85.5%")]
    public void AsPercentage_ReturnsExpectedString(double value, int? decimalPlaces, string expected)
    {
        Assert.Equal(expected, value.AsPercentage(decimalPlaces));
    }
}