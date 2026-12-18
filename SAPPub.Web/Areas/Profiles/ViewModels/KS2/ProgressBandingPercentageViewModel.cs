using SAPPub.Core.Enums;
using SAPPub.Core.ValueObjects;
using SAPPub.Web.Helpers;

namespace SAPPub.Web.Areas.Profiles.ViewModels.KS2;

public record ProgressBandingPercentageViewModel(ProgressBanding? Banding, DisplayField<CodedDouble> Percentage)
{
    public static ProgressBandingPercentageViewModel Map((ProgressBanding? ProgressBanding, CodedDouble Percentage) item) =>
        new(item.ProgressBanding, item.Percentage.ToDisplayField());
}
