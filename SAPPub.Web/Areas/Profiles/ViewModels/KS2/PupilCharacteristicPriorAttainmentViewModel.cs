using SAPPub.Core.Enums;
using SAPPub.Core.ServiceModels;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Web.Models.Config;

namespace SAPPub.Web.Areas.Profiles.ViewModels.KS2;

public class PupilCharacteristicPriorAttainmentViewModel : PupilCharacteristicBaseViewModel
{
    public required IReadOnlyList<PriorAttainmentProgressSectionViewModel> PriorAttainmentSections { get; init; }

    public static PupilCharacteristicPriorAttainmentViewModel Map(
        KS2PriorAttainmentPupilProgress priorAttainmentPupilProgress,
        EstablishmentMinimumServiceModel? establishment,
        UrlLinksOptions urlLinksOptions
        )
    {
        ArgumentNullException.ThrowIfNull(establishment);
        
        const PupilCharacteristic characteristic = PupilCharacteristic.PupilsWithDifferentStartingPoints;

        (string Id, string StartingPoint, IReadOnlyList<PupilProgressSectionViewModel> Sections)[] groups =
        [
            ("low", "Low attainment", Map(priorAttainmentPupilProgress.LowPriorAttainers, establishment, characteristic, urlLinksOptions).Sections),
            ("mid", "Middle attainment", Map(priorAttainmentPupilProgress.MidPriorAttainers, establishment, characteristic, urlLinksOptions).Sections),
            ("high", "High attainment", Map(priorAttainmentPupilProgress.HighPriorAttainers, establishment, characteristic, urlLinksOptions).Sections)
        ];
        var localAuthorityName = GetLaName(establishment);

        return new PupilCharacteristicPriorAttainmentViewModel
        {
            URN = establishment.URN,
            SchoolName = establishment.EstablishmentName,
            IsKS2 = establishment.IsKS2,
            IsKS4 = establishment.IsKS4,
            IsKS5 = establishment.IsKS5,
            SelectedPupilCharacteristic = characteristic,
            Ks2Bandings = null!,
            LocalAuthorityName = localAuthorityName,
            TechnicalGuideLinkUrl = urlLinksOptions.PrimaryAttainmentGroupingsTechnicalGuide.Url,
            TechnicalGuideLinkNewTab = urlLinksOptions.PrimaryAttainmentGroupingsTechnicalGuide.NewTab,
            PhaseOfEducationId = establishment.PhaseOfEducationId,
            AgeRangeLow = establishment.AgeRangeLow,
            AgeRangeHigh = establishment.AgeRangeHigh,
            PriorAttainmentSections = [.. groups[0].Sections
                .Select((section, subjectIndex) => new PriorAttainmentProgressSectionViewModel
                {
                    Subject = section.Subject,
                    LocalAuthorityName = localAuthorityName,
                    Rows = [.. groups.Select(group => new PriorAttainmentProgressRowViewModel 
                    { 
                        Id = group.Id,
                        StartingPoint = group.StartingPoint,
                        Score = group.Sections[subjectIndex].Score,
                        LocalAuthorityScore = group.Sections[subjectIndex].LocalAuthorityScore,
                        EnglandScore = group.Sections[subjectIndex].EnglandScore
                    })]
                })]
        };

    }

}
