using SAPPub.Core.Entities;
using SAPPub.Core.ValueObjects;

namespace SAPPub.Core.ServiceModels.Performance;

public class ProgressScoreModel
{
    public CodedDouble Score { get; init; }

    public CodedString BandingRating { get; init; }

    public RelativeYearValues<CodedDouble> ScoreByYear { get; init; } = new()
    {
        CurrentYear = CodedDouble.Empty,
        PreviousYear = CodedDouble.Empty,
        TwoYearsAgo = CodedDouble.Empty
    };

    public RelativeYearValues<CodedString> BandingRatingByYear { get; init; } = new()
    {
        CurrentYear = CodedString.Empty,
        PreviousYear = CodedString.Empty,
        TwoYearsAgo = CodedString.Empty
    };

    public RelativeYearValues<CodedDouble> EnglandAverageScoreByYear { get; init; } = new()
    {
        CurrentYear = CodedDouble.Empty,
        PreviousYear = CodedDouble.Empty,
        TwoYearsAgo = CodedDouble.Empty
    };

    public RelativeYearValues<CodedString> ProgressSignificance { get; init; } = new()
    {
        CurrentYear = CodedString.Empty,
        PreviousYear = CodedString.Empty,
        TwoYearsAgo = CodedString.Empty
    };

    public CodedDouble ConfidenceLevelUpper { get; init; }

    public CodedDouble ConfidenceLevelLower { get; init; }

    public CodedDouble EnglandAverageScore { get; init; }

    public CodedString BandingContextDescription { get; init; }

    public CodedDouble[] ProgressBandingPercentages { get; init; } = [];
}
