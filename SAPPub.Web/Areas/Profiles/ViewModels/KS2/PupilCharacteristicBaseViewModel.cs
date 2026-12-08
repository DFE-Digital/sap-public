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

    public string CurrentAcademicYearDisplayName => Ks4AcademicYearHelper.GetDisplayName(AcademicYearSelection.Current);

    public string Heading => SelectedPupilCharacteristic.GetDisplayName() ?? string.Empty;

    public string LocalAuthorityName { get; set; } = string.Empty;

    public int? TypeOfEstablishmentId { get; set; }

    public bool IsSpecialSchool { get; set; } = false;

    public CodedDouble? EstablishmentReadingScore { get; init; }
    public CodedDouble? EstablishmentWritingScore { get; init; }
    public CodedDouble? EstablishmentMathsScore { get; init; }

    public CodedDouble? LocalAuthorityReadingScore { get; init; }
    public CodedDouble? LocalAuthorityWritingScore { get; init; }
    public CodedDouble? LocalAuthorityMathsScore { get; init; }

    public CodedDouble? EnglandReadingScore { get; init; }
    public CodedDouble? EnglandWritingScore { get; init; }
    public CodedDouble? EnglandMathsScore { get; init; }

    public CodedDouble? ProgressReadingScore { get; init; }
    public CodedDouble? ProgressWritingScore { get; init; }
    public CodedDouble? ProgressMathsScore { get; init; }

    public IReadOnlyList<PupilProgressSectionViewModel> Sections =>
    [
        CreateSection("Reading", 0, EstablishmentReadingScore, LocalAuthorityReadingScore, EnglandReadingScore, ProgressReadingScore),
        CreateSection("Writing", 1, EstablishmentWritingScore, LocalAuthorityWritingScore, EnglandWritingScore, ProgressWritingScore),
        CreateSection("Maths", 2, EstablishmentMathsScore, LocalAuthorityMathsScore, EnglandMathsScore, ProgressMathsScore)
    ];

    private PupilProgressSectionViewModel CreateSection(
        string subject,
        int bandingIndex,
        CodedDouble? score,
        CodedDouble? localAuthorityScore,
        CodedDouble? englandScore,
        CodedDouble? progressScore) => new()
        {
            Subject = subject,
            SchoolName = SchoolName,
            LocalAuthorityName = LocalAuthorityName,
            Banding = Ks2Bandings[bandingIndex],
            Score = score.ToDisplayField(),
            LocalAuthorityScore = localAuthorityScore.ToDisplayField(),
            EnglandScore = englandScore.ToDisplayField(),
            SmallNumberOfPupilsWarning = Ks2SmallNumberOfPupilsWarning,
            IsSpecialSchool = IsSpecialSchool,
            ProgressScore = progressScore.ToDisplayField()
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
            LocalAuthorityReadingScore = kS2PupilPerformanceBandings.LocalAuthorityReadingScore,
            LocalAuthorityWritingScore = kS2PupilPerformanceBandings.LocalAuthorityWritingScore,
            LocalAuthorityMathsScore = kS2PupilPerformanceBandings.LocalAuthorityMathsScore,
            EnglandReadingScore = kS2PupilPerformanceBandings.EnglandAverageReadingScore,
            EnglandWritingScore = kS2PupilPerformanceBandings.EnglandAverageWritingScore,
            EnglandMathsScore = kS2PupilPerformanceBandings.EnglandAverageMathsScore,
            LocalAuthorityName = CommonHelper.GetLocalAuthorityDisplayName(establishment.LAName),
            TechnicalGuideLinkUrl = urlLinksOptions.PrimaryAttainmentGroupingsTechnicalGuide.Url,
            TechnicalGuideLinkNewTab = urlLinksOptions.PrimaryAttainmentGroupingsTechnicalGuide.NewTab,
            IsSpecialSchool = establishment.TypeOfEstablishment.IsSpecialSchool
        };
    }
}
