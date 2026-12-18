using SAPPub.Core.Enums;
using SAPPub.Core.ValueObjects;

namespace SAPPub.Core.Extensions;

public static class MeasureExtensions
{
    public static string? DisplayText(
        this Measure measure, 
        string notAvailableText = "Not available",
        int? decimalPlaces = null)
    {
        if (!measure.Value.HasValue)
        {
            return notAvailableText;
        }

        var value = measure.Value.Value!.Value;

        return measure.Unit == DataUnit.Percentage ? value.AsPercentage(decimalPlaces) : value.ToDisplayString(decimalPlaces);
    }
}
