using SAPPub.Core.Enums;
using SAPPub.Core.ServiceModels;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Core.ValueObjects;
using SAPPub.Web.Areas.Profiles.ViewModels.Overview;
using SAPPub.Web.Helpers;
using SAPPub.Web.Models.Config;

namespace SAPPub.Web.Areas.Profiles.ViewModels.KS2;

public class PupilCharacteristicBaseViewModel : KS2BandingsBaseViewModel
{
    public PupilCharacteristic SelectedPupilCharacteristic { get; set; }

    public string? TechnicalGuideLinkUrl { get; set; }
    public bool TechnicalGuideLinkNewTab { get; set; }
    public string? AccountabilityMeasuresGuidanceLinkUrl { get; set; }
    public bool AccountabilityMeasuresGuidanceLinkNewTab { get; set; }

    public string CurrentAcademicYearDisplayName => Ks4AcademicYearHelper.GetDisplayName(AcademicYearSelection.Current);

    public string Heading => SelectedPupilCharacteristic.GetDisplayName() ?? string.Empty;

    public string CharacteristicName { get; set; } = string.Empty;

    public string LocalAuthorityName { get; set; } = string.Empty;

    public int? TypeOfEstablishmentId { get; set; }

    public bool IsSpecialSchool { get; set; } = false;

    public CodedDouble? EstablishmentReadingScore { get; init; }
    public CodedDouble? EstablishmentWritingScore { get; init; }
    public CodedDouble? EstablishmentMathsScore { get; init; }

    public CodedDouble? EstablishmentEligiblePupilCount { get; init; }
    public CodedDouble? EstablishmentReadingEligbilityPercent { get; init; }
    public CodedDouble? EstablishmentWritingEligbilityPercent { get; init; }
    public CodedDouble EstablishmentMathsEligbilityPercent { get; init; }


    public CodedDouble? LocalAuthorityReadingScore { get; init; }
    public CodedDouble? LocalAuthorityWritingScore { get; init; }
    public CodedDouble? LocalAuthorityMathsScore { get; init; }

    public CodedDouble? EnglandReadingScore { get; init; }
    public CodedDouble? EnglandWritingScore { get; init; }
    public CodedDouble? EnglandMathsScore { get; init; }

    public (ProgressBanding? ProgressBanding, CodedDouble ReadingProgressBandingPercentages)[] ReadingProgressBandingPercentages { get; init; } = [(null, CodedDouble.Empty)];
    public (ProgressBanding? ProgressBanding, CodedDouble WritingProgressBandingPercentages)[] WritingProgressBandingPercentages { get; init; } = [(null, CodedDouble.Empty)];
    public (ProgressBanding? ProgressBanding, CodedDouble MathsProgressBandingPercentages)[] MathsProgressBandingPercentages { get; init; } = [(null, CodedDouble.Empty)];

    public CodedDouble? ProgressReadingScore { get; init; }
    public CodedDouble? ProgressWritingScore { get; init; }
    public CodedDouble? ProgressMathsScore { get; init; }

    public string? PhaseOfEducationId { get; set; } = string.Empty;
    public string AgeRangeLow { get; set; } = string.Empty;
    public string AgeRangeHigh { get; set; } = string.Empty;

    public IReadOnlyList<PupilProgressSectionViewModel> Sections =>
    [
        CreateSection("Reading", 0, EstablishmentReadingScore, LocalAuthorityReadingScore, EnglandReadingScore, EstablishmentEligiblePupilCount, EstablishmentReadingEligbilityPercent, ReadingProgressBandingPercentages, ProgressReadingScore),
        CreateSection("Writing", 1, EstablishmentWritingScore, LocalAuthorityWritingScore, EnglandWritingScore, EstablishmentEligiblePupilCount, EstablishmentWritingEligbilityPercent, WritingProgressBandingPercentages, ProgressWritingScore),
        CreateSection("Maths", 2, EstablishmentMathsScore, LocalAuthorityMathsScore, EnglandMathsScore, EstablishmentEligiblePupilCount, EstablishmentMathsEligbilityPercent, MathsProgressBandingPercentages, ProgressMathsScore)
    ];

    public IReadOnlyList<PupilProgressSectionViewModel> SectionsWithSubsections =>
    [
        CreateSection("Reading", 0, EstablishmentReadingScore, LocalAuthorityReadingScore, EnglandReadingScore, EstablishmentEligiblePupilCount, EstablishmentReadingEligbilityPercent, ReadingProgressBandingPercentages, ProgressReadingScore),
        CreateSection("Writing", 1, EstablishmentWritingScore, LocalAuthorityWritingScore, EnglandWritingScore, EstablishmentEligiblePupilCount, EstablishmentWritingEligbilityPercent, WritingProgressBandingPercentages, ProgressWritingScore),
        CreateSection("Maths", 2, EstablishmentMathsScore, LocalAuthorityMathsScore, EnglandMathsScore, EstablishmentEligiblePupilCount, EstablishmentMathsEligbilityPercent, MathsProgressBandingPercentages, ProgressMathsScore)
    ];

    private PupilProgressSectionViewModel CreateSection(
        string subject,
        int bandingIndex,
        CodedDouble? score,
        CodedDouble? localAuthorityScore,
        CodedDouble? englandScore,
        CodedDouble? numberOfPupilsEligible,
        CodedDouble? percentageOfEligiblePupilsIncluded,
        (ProgressBanding? ProgressBanding, CodedDouble Percentage)[] progressBandingPercentages,
        CodedDouble? progressScore) => new ()
        {
            Subject = subject,
            SchoolName = SchoolName,
            LocalAuthorityName = LocalAuthorityName,
            Banding = Ks2Bandings is null ? null : Ks2Bandings![bandingIndex],
            Score = score.ToDisplayField(),
            LocalAuthorityScore = localAuthorityScore.ToDisplayField(),
            EnglandScore = englandScore.ToDisplayField(),
            NumberOfPupilsEligible = numberOfPupilsEligible.ToDisplayField(),
            PercentageOfEligiblePupilsIncluded = percentageOfEligiblePupilsIncluded.ToDisplayField(),
            ProgressBandingPercentages = [.. progressBandingPercentages.Select(ProgressBandingPercentageViewModel.Map)],
            SmallNumberOfPupilsWarning = Ks2SmallNumberOfPupilsWarning,
            TechnicalGuideLinkUrl = TechnicalGuideLinkUrl,
            TechnicalGuideLinkNewTab = TechnicalGuideLinkNewTab,
            AccountabilityMeasuresGuidanceLinkUrl = AccountabilityMeasuresGuidanceLinkUrl,
            AccountabilityMeasuresGuidanceLinkNewTab = AccountabilityMeasuresGuidanceLinkNewTab,
            IsSpecialSchool = IsSpecialSchool,
            ProgressScore = progressScore.ToDisplayField(),
            PhaseOfEducationId = PhaseOfEducationId,
            AgeRangeLow = AgeRangeLow,
            AgeRangeHigh = AgeRangeHigh
        };
 
    public static PupilCharacteristicBaseViewModel Map(
        KS2PupilPerformanceBandings kS2PupilPerformanceBandings, 
        EstablishmentMinimumServiceModel establishment, 
        PupilCharacteristic characteristic,
        UrlLinksOptions urlLinksOptions)
    {
        return new PupilCharacteristicBaseViewModel
        {
            URN = establishment.URN,
            SchoolName = establishment.EstablishmentName,
            IsKS2 = establishment.IsKS2,
            IsKS4 = establishment.IsKS4,
            IsKS5 = establishment.IsKS5,
            SelectedPupilCharacteristic = characteristic,
            Ks2Bandings =
            [
                ProgressBandingSummaryViewModel.Map("Reading", kS2PupilPerformanceBandings.EstablishmentReadingProgressBanding, kS2PupilPerformanceBandings.EstablishmentReadingProgressSignificance),
                ProgressBandingSummaryViewModel.Map("Writing", kS2PupilPerformanceBandings.EstablishmentWritingProgressBanding, kS2PupilPerformanceBandings.EstablishmentWritingProgressSignificance),
                ProgressBandingSummaryViewModel.Map("Maths", kS2PupilPerformanceBandings.EstablishmentMathsProgressBanding, kS2PupilPerformanceBandings.EstablishmentMathsProgressSignificance)
            ],
            EstablishmentReadingScore = kS2PupilPerformanceBandings.EstablishmentReadingScore,
            EstablishmentWritingScore = kS2PupilPerformanceBandings.EstablishmentWritingScore,
            EstablishmentMathsScore = kS2PupilPerformanceBandings.EstablishmentMathsScore,
            EstablishmentEligiblePupilCount = kS2PupilPerformanceBandings.EstablishmentEligiblePupilCount,
            EstablishmentReadingEligbilityPercent = kS2PupilPerformanceBandings.EstablishmentReadingEligbilityPercent,
            EstablishmentWritingEligbilityPercent = kS2PupilPerformanceBandings.EstablishmentWritingEligbilityPercent,
            EstablishmentMathsEligbilityPercent = kS2PupilPerformanceBandings.EstablishmentMathsEligbilityPercent,
            LocalAuthorityReadingScore = kS2PupilPerformanceBandings.LocalAuthorityReadingScore,
            LocalAuthorityWritingScore = kS2PupilPerformanceBandings.LocalAuthorityWritingScore,
            LocalAuthorityMathsScore = kS2PupilPerformanceBandings.LocalAuthorityMathsScore,
            EnglandReadingScore = kS2PupilPerformanceBandings.EnglandAverageReadingScore,
            EnglandWritingScore = kS2PupilPerformanceBandings.EnglandAverageWritingScore,
            EnglandMathsScore = kS2PupilPerformanceBandings.EnglandAverageMathsScore,
            ReadingProgressBandingPercentages = kS2PupilPerformanceBandings.ReadingProgressBandingPercentages,
            WritingProgressBandingPercentages = kS2PupilPerformanceBandings.WritingProgressBandingPercentages,
            MathsProgressBandingPercentages = kS2PupilPerformanceBandings.MathsProgressBandingPercentages,
            LocalAuthorityName = GetLaName(establishment),
            TechnicalGuideLinkUrl = urlLinksOptions.PrimaryAttainmentGroupingsTechnicalGuide.Url,
            TechnicalGuideLinkNewTab = urlLinksOptions.PrimaryAttainmentGroupingsTechnicalGuide.NewTab,
            AccountabilityMeasuresGuidanceLinkUrl = urlLinksOptions.PrimaryAccountabilityMeasuresGuidance.Url,
            AccountabilityMeasuresGuidanceLinkNewTab = urlLinksOptions.PrimaryAccountabilityMeasuresGuidance.NewTab,
            IsSpecialSchool = establishment.TypeOfEstablishment.IsSpecialSchool,
            PhaseOfEducationId = establishment.PhaseOfEducationId,
            AgeRangeLow = establishment.AgeRangeLow,
            AgeRangeHigh = establishment.AgeRangeHigh
        };
    }

    public static IReadOnlyList<PupilCharacteristicBaseViewModel> MapCollectionWithoutBandings(
        KS2PupilPerformanceBandings[] kS2PupilPerformanceBandings,
        EstablishmentMinimumServiceModel establishment,
        PupilCharacteristic characteristic,
        UrlLinksOptions urlLinksOptions)
    {
        return
            [.. kS2PupilPerformanceBandings.Select(pupilPerformance => new PupilCharacteristicBaseViewModel() {
                URN = establishment.URN,
                SchoolName = establishment.EstablishmentName,
                IsKS2 = establishment.IsKS2,
                IsKS4 = establishment.IsKS4,
                IsKS5 = establishment.IsKS5,
                Ks2Bandings = null,
                SelectedPupilCharacteristic = characteristic,
                CharacteristicName = pupilPerformance.CharacteristicName,
                EstablishmentReadingScore = pupilPerformance.EstablishmentReadingScore,
                EstablishmentWritingScore = pupilPerformance.EstablishmentWritingScore,
                EstablishmentMathsScore = pupilPerformance.EstablishmentMathsScore,
                LocalAuthorityReadingScore = pupilPerformance.LocalAuthorityReadingScore,
                LocalAuthorityWritingScore = pupilPerformance.LocalAuthorityWritingScore,
                LocalAuthorityMathsScore = pupilPerformance.LocalAuthorityMathsScore,
                EnglandReadingScore = pupilPerformance.EnglandAverageReadingScore,
                EnglandWritingScore = pupilPerformance.EnglandAverageWritingScore,
                EnglandMathsScore = pupilPerformance.EnglandAverageMathsScore,
                LocalAuthorityName = GetLaName(establishment),
                TechnicalGuideLinkUrl = urlLinksOptions.PrimaryAttainmentGroupingsTechnicalGuide.Url,
                TechnicalGuideLinkNewTab = urlLinksOptions.PrimaryAttainmentGroupingsTechnicalGuide.NewTab
            })];
    }
}
