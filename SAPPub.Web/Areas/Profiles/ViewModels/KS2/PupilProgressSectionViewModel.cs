using SAPPub.Core.Enums;
using SAPPub.Core.ValueObjects;
using SAPPub.Web.Areas.Profiles.ViewModels.Overview;
using SAPPub.Web.Helpers;

namespace SAPPub.Web.Areas.Profiles.ViewModels.KS2;

public class PupilProgressSectionViewModel
{
    public required string Subject { get; init; }
    public required string SchoolName { get; init; }
    public required string LocalAuthorityName { get; init; }
    public required ProgressBandingSummaryViewModel? Banding { get; init; }
    public required DisplayField<CodedDouble> Score { get; init; }
    public required DisplayField<CodedDouble> LocalAuthorityScore { get; init; }
    public required DisplayField<CodedDouble> EnglandScore { get; init; }
    public string? SmallNumberOfPupilsWarning { get; init; }
    public int? TypeOfEstablishmentId { get; set; }
    public bool IsSpecialSchool { get; set; } = false;
    public required DisplayField<CodedDouble> ProgressScore { get; init; }
    public required DisplayField<CodedDouble> NumberOfPupilsEligible { get; init; }
    public required DisplayField<CodedDouble> PercentageOfEligiblePupilsIncluded { get; init; }
    public string? TechnicalGuideLinkUrl { get; set; }
    public bool TechnicalGuideLinkNewTab { get; set; }
    public string? AccountabilityMeasuresGuidanceLinkUrl { get; set; }
    public bool AccountabilityMeasuresGuidanceLinkNewTab { get; set; }
    public string? PhaseOfEducationId { get; init; }
    public string AgeRangeLow { get; init; } = string.Empty;
    public string AgeRangeHigh { get; init; } = string.Empty;

    public IReadOnlyList<ProgressBandingPercentageViewModel> ProgressBandingPercentages { get; init; } = [];

    public DisplayField<CodedDouble> GetBandingPercentage(ProgressBanding banding) =>
        ProgressBandingPercentages.FirstOrDefault(p => p.Banding == banding)?.Percentage
        ?? DisplayField<CodedDouble>.NotAvailable();

    public List<PupilProgressSectionViewModel> SubSections { get; init; } = [];
}
