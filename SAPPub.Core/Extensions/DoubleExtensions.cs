using System.Globalization;

namespace SAPPub.Core.Extensions;

public static class DoubleExtensions
{
    public static string? AsPercentage(this double value, int? decimalPlaces = null) => $"{value.ToDisplayString(decimalPlaces)}%";

    public static string ToDisplayString(this double value, int? decimalPlaces = null) =>
        decimalPlaces is int dp ? value.ToString($"F{dp}", CultureInfo.InvariantCulture) : value.ToString();
}