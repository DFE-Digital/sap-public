using SAPPub.Core.Enums;
using SAPPub.Core.Tests.TestBuilders;
using SAPPub.Core.ValueObjects;
using SAPPub.Core.Extensions;

namespace SAPPub.Core.Tests.Extensions;

public class MeasureExtensionsTests
{
    [Theory]
    [InlineData(DataUnit.Percentage, null, "85%")]
    [InlineData(DataUnit.Percentage, 1, "85.0%")]
    [InlineData(DataUnit.Count, null, "85")]
    [InlineData(DataUnit.Count, 1, "85.0")]
    public void DisplayText_FormatsValue(DataUnit unit, int? decimalPlaces, string expected)
    {
        var measure = new Measure { Value = CodedDoubleFactory.Create(85), Unit = unit };
        Assert.Equal(expected, measure.DisplayText(decimalPlaces: decimalPlaces));
    }

    [Theory]
    [InlineData(DataUnit.Percentage)]
    [InlineData(DataUnit.Count)]
    public void DisplayText_ReturnsNotAvailableText_WhenValueIsNull(DataUnit unit)
    {
        var measure = new Measure { Value = CodedDoubleFactory.Create(null), Unit = unit };
        Assert.Equal("Not available", measure.DisplayText());
    }
}