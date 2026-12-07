using SAPPub.Core.Enums;
using SAPPub.Core.ValueObjects;

namespace SAPPub.Core.ServiceModels.Performance;

public class KS2PupilPerformanceBandings
{
    public required string Urn { get; init; }

    /// <summary>
    /// Gets the name of the characteristic used to group the performance bandings (eg, Girls/Boys, Disadvantaged/Non-disadvantaged, EAL/Non-EAL).
    /// </summary>
    public string CharacteristicName { get; init; } = string.Empty;
    public CodedDouble EstablishmentReadingScore { get; init; }
    public CodedString? EstablishmentReadingProgressBanding { get; init; }

    public CodedDouble EstablishmentWritingScore { get; init; }
    public CodedString? EstablishmentWritingProgressBanding { get; init; }

    public CodedDouble EstablishmentMathsScore { get; init; }
    public CodedString? EstablishmentMathsProgressBanding { get; init; }

    public CodedString? EstablishmentReadingProgressSignificance { get; init; }
    public CodedString? EstablishmentWritingProgressSignificance { get; init; }
    public CodedString? EstablishmentMathsProgressSignificance { get; init; }

    public CodedDouble EstablishmentEligiblePupilCount { get; init; }
    public CodedDouble EstablishmentReadingEligbilityPercent { get; init; }
    public CodedDouble EstablishmentWritingEligbilityPercent { get; init; }
    public CodedDouble EstablishmentMathsEligbilityPercent { get; init; }


    public CodedDouble? LocalAuthorityReadingScore { get; init; }
    public CodedDouble? LocalAuthorityWritingScore { get; init; }
    public CodedDouble? LocalAuthorityMathsScore { get; init; }

    public CodedDouble? EnglandAverageReadingScore { get; init; }
    public CodedDouble? EnglandAverageWritingScore { get; init; }
    public CodedDouble? EnglandAverageMathsScore { get; init; }

    public (ProgressBanding? ProgressBanding, CodedDouble ReadingProgressBandingPercentages)[] ReadingProgressBandingPercentages { get; init; } = [(null, CodedDouble.Empty)];
    public (ProgressBanding? ProgressBanding, CodedDouble WritingProgressBandingPercentages)[] WritingProgressBandingPercentages { get; init; } = [(null, CodedDouble.Empty)];
    public (ProgressBanding? ProgressBanding, CodedDouble MathsProgressBandingPercentages)[] MathsProgressBandingPercentages { get; init; } = [(null, CodedDouble.Empty)];

}
