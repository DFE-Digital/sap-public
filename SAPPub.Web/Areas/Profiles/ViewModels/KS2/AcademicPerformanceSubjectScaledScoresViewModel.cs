using SAPPub.Core.Enums;
using SAPPub.Core.ServiceModels;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Web.Areas.Profiles.ViewModels.Performance;
using SAPPub.Web.Helpers;
using SAPPub.Web.Models;
using SAPPub.Web.Models.Charts;

namespace SAPPub.Web.Areas.Profiles.ViewModels.KS2;

public class AcademicPerformanceSubjectScaledScoresViewModel : BaseViewModel
{
    public string CurrentAcademicYearDisplayName => Ks2AcademicYearHelper.GetDisplayName(AcademicYearSelection.Current);

    public required DataViewModel AllReadData { get; set; }

    public required DataOverTimeViewModel AllReadOverTimeData { get; set; }

    public required DataViewModel AllMathsData { get; set; }

    public required DataOverTimeViewModel AllMathsOverTimeData { get; set; }
    
    public required DisplayField<bool> HasReadEstablishmentData { get; set; }

    public required DisplayField<bool> HasMathsEstablishmentData { get; set; }

    public required DataViewModel ReadThreeYearAverageData { get; set; }

    public required DataViewModel MathsThreeYearAverageData { get; set; }

    public required ScaledScoresViewModel GirlsAndBoys { get; set; }
    public required ScaledScoresViewModel EnglishAsAnAdditionalLanguage { get; set; }
    public required ScaledScoresViewModel NonMobilePupils { get; set; }
    public required ScaledScoresViewModel DisadvantagedPupils { get; set; }
    public required ScaledScoresViewModel NonDisadvantagedPupils { get; set; }
    public required ScaledScoresViewModel PriorAttainment { get; set; }

    public static AcademicPerformanceSubjectScaledScoresViewModel Map(EstablishmentMinimumServiceModel establishment, KS2ScaledScoreModel scaledScoreModel)
    {
        var laAverageLabel = CommonHelper.GetLocalAuthorityDisplayName(establishment.LAName);

        var hasReadEstablishmentData = new[]
        {
            scaledScoreModel.ReadAverageEstablishment.CurrentYear.Value,
            scaledScoreModel.ReadAverageEstablishment.PreviousYear.Value,
            scaledScoreModel.ReadAverageEstablishment.TwoYearsAgo.Value,
        }.All(d => d is double v && v != 0);

        var hasMathsEstablishmentData = new[]
{
            scaledScoreModel.MathsAverageEstablishment.CurrentYear.Value,
            scaledScoreModel.MathsAverageEstablishment.PreviousYear.Value,
            scaledScoreModel.MathsAverageEstablishment.TwoYearsAgo.Value,
        }.All(d => d is double v && v != 0);


        var allReadData = new DataViewModel
        {
            Labels = ["School", laAverageLabel, Constants.Constants.EnglandAverage],
            Data = [scaledScoreModel.ReadAverageEstablishment.CurrentYear.Value, scaledScoreModel.ReadAverageLA.CurrentYear.Value, scaledScoreModel.ReadAverageEngland.CurrentYear.Value],
        };

        var allMathsData = new DataViewModel
        {
            Labels = ["School", laAverageLabel, Constants.Constants.EnglandAverage],
            Data = [scaledScoreModel.MathsAverageEstablishment.CurrentYear.Value, scaledScoreModel.MathsAverageLA.CurrentYear.Value, scaledScoreModel.MathsAverageEngland.CurrentYear.Value],
        };

        var allReadOverTimeData = GetDataOverTimeViewModel(
            scaledScoreModel.ReadAverageEstablishment.TwoYearsAgo.Value, scaledScoreModel.ReadAverageEstablishment.PreviousYear.Value, scaledScoreModel.ReadAverageEstablishment.CurrentYear.Value,
            scaledScoreModel.ReadAverageLA.TwoYearsAgo.Value, scaledScoreModel.ReadAverageLA.PreviousYear.Value, scaledScoreModel.ReadAverageLA.CurrentYear.Value,
            scaledScoreModel.ReadAverageEngland.TwoYearsAgo.Value, scaledScoreModel.ReadAverageEngland.PreviousYear.Value, scaledScoreModel.ReadAverageEngland.CurrentYear.Value,
            laAverageLabel);

        var allMathsOverTimeData = GetDataOverTimeViewModel(
            scaledScoreModel.MathsAverageEstablishment.TwoYearsAgo.Value, scaledScoreModel.MathsAverageEstablishment.PreviousYear.Value, scaledScoreModel.MathsAverageEstablishment.CurrentYear.Value,
            scaledScoreModel.MathsAverageLA.TwoYearsAgo.Value, scaledScoreModel.MathsAverageLA.PreviousYear.Value, scaledScoreModel.MathsAverageLA.CurrentYear.Value,
            scaledScoreModel.MathsAverageEngland.TwoYearsAgo.Value, scaledScoreModel.MathsAverageEngland.PreviousYear.Value, scaledScoreModel.MathsAverageEngland.CurrentYear.Value,
            laAverageLabel);

        var readThreeYearAverage = new DataViewModel
        {
            Labels = ["School", laAverageLabel, "England average"],
            Data =
            [
                scaledScoreModel.EstablishmentReadThreeYearAverage.Value,
                scaledScoreModel.LocalAuthorityReadThreeYearAverage.Value,
                scaledScoreModel.EnglandReadThreeYearAverage.Value
            ],
        };

        var mathsThreeYearAverage = new DataViewModel
        {
            Labels = ["School", laAverageLabel, "England average"],
            Data =
            [
                scaledScoreModel.EstablishmentMathsThreeYearAverage.Value,
                scaledScoreModel.LocalAuthorityMathsThreeYearAverage.Value,
                scaledScoreModel.EnglandMathsThreeYearAverage.Value
            ],
        };

        return new AcademicPerformanceSubjectScaledScoresViewModel
        {
            URN = establishment.URN,
            SchoolName = establishment.EstablishmentName,
            IsKS2 = establishment.IsKS2,
            IsKS4 = establishment.IsKS4,
            IsKS5 = establishment.IsKS5,
            AllReadData = allReadData,
            AllReadOverTimeData = allReadOverTimeData,
            AllMathsData = allMathsData,
            AllMathsOverTimeData = allMathsOverTimeData,
            HasReadEstablishmentData = hasReadEstablishmentData.ToDisplayField(),
            HasMathsEstablishmentData = hasMathsEstablishmentData.ToDisplayField(),
            MathsThreeYearAverageData = mathsThreeYearAverage,
            ReadThreeYearAverageData = readThreeYearAverage,
            GirlsAndBoys = GetScaledScoresViewModel(PupilGroup, 
                [
                    new() { RowTitle = "Girls", AverageMathsScore =  scaledScoreModel.GirlsAverageMaths.ToDisplayField(), AverageReadingScore =  scaledScoreModel.GirlsAverageReading.ToDisplayField()  },
                    new() { RowTitle = "Boys", AverageMathsScore =  scaledScoreModel.BoysAverageMaths.ToDisplayField(), AverageReadingScore =  scaledScoreModel.BoysAverageReading.ToDisplayField()  },
                    new() { RowTitle = AllPupilsAtTheSchool, AverageMathsScore =  scaledScoreModel.AllPupilsAverageMaths.ToDisplayField(), AverageReadingScore =  scaledScoreModel.AllPupilsAverageReading.ToDisplayField() },
                ]),

            EnglishAsAnAdditionalLanguage = GetScaledScoresViewModel(PupilGroup,
                [
                    new() { RowTitle = "Pupils with EAL", AverageMathsScore =  scaledScoreModel.EALAverageMaths.ToDisplayField(), AverageReadingScore =  scaledScoreModel.EALAverageReading.ToDisplayField() },
                    new() { RowTitle = AllPupilsAtTheSchool, AverageMathsScore =  scaledScoreModel.EALTotalAverageMaths.ToDisplayField(), AverageReadingScore =  scaledScoreModel.EALTotalAverageReading.ToDisplayField() },
                ]),
            NonMobilePupils = GetScaledScoresViewModel(PupilGroup,
                [
                    new() { RowTitle = "Non-mobile pupils", AverageMathsScore =  scaledScoreModel.NonMobileAverageMaths.ToDisplayField(), AverageReadingScore =  scaledScoreModel.NonMobileAverageReading.ToDisplayField() },
                    new() { RowTitle = AllPupilsAtTheSchool, AverageMathsScore =  scaledScoreModel.AllPupilsAverageMaths.ToDisplayField(), AverageReadingScore =  scaledScoreModel.AllPupilsAverageReading.ToDisplayField() },
                ]),
            DisadvantagedPupils = GetScaledScoresViewModel($"{PupilGroup} (Disadvantaged)",
                [
                    new() { RowTitle = "School", AverageMathsScore =  scaledScoreModel.DisadvantagedAverageMathsEstablishment.ToDisplayField(), AverageReadingScore =  scaledScoreModel.DisadvantagedAverageReadingEstablishment.ToDisplayField() },
                    new() { RowTitle = $"{scaledScoreModel.LAName} average", AverageMathsScore =  scaledScoreModel.DisadvantagedAverageMathsLA.ToDisplayField(), AverageReadingScore =  scaledScoreModel.DisadvantagedAverageReadingLA.ToDisplayField() },
                    new() { RowTitle = Constants.Constants.EnglandAverage, AverageMathsScore =  scaledScoreModel.DisadvantagedAverageMathsEngland.ToDisplayField(), AverageReadingScore =  scaledScoreModel.DisadvantagedAverageReadingEngland.ToDisplayField() },
                ]),
            NonDisadvantagedPupils = GetScaledScoresViewModel($"{PupilGroup} (Non-disadvantaged)",
                [
                    new() { RowTitle = $"{scaledScoreModel.LAName} average", AverageMathsScore =  scaledScoreModel.NonDisadvantagedAverageMathsLA.ToDisplayField(), AverageReadingScore =  scaledScoreModel.NonDisadvantagedAverageReadingLA.ToDisplayField() },
                    new() { RowTitle = Constants.Constants.EnglandAverage, AverageMathsScore =  scaledScoreModel.NonDisadvantagedAverageMathsEngland.ToDisplayField(), AverageReadingScore =  scaledScoreModel.NonDisadvantagedAverageReadingEngland.ToDisplayField() },
                ]),
            PriorAttainment = GetScaledScoresViewModel($"{PupilGroup} (Prior Attainment)",
                [
                    new() { RowTitle = "Low", AverageReadingScore = scaledScoreModel.PriorAttainmentReadingLowAvgScorePct.ToDisplayField(), AverageMathsScore = scaledScoreModel.PriorAttainmentMathsLowAvgScorePct.ToDisplayField() },
                    new() { RowTitle = "Middle", AverageReadingScore = scaledScoreModel.PriorAttainmentReadingMidAvgScorePct.ToDisplayField(), AverageMathsScore = scaledScoreModel.PriorAttainmentMathsMidAvgScorePct.ToDisplayField() },
                    new() { RowTitle = "High", AverageReadingScore = scaledScoreModel.PriorAttainmentReadingHighAvgScorePct.ToDisplayField(), AverageMathsScore = scaledScoreModel.PriorAttainmentMathsHighAvgScorePct.ToDisplayField() },
                    new() { RowTitle = Constants.Constants.AllPupils, AverageReadingScore = scaledScoreModel.AllPupilsAverageReading.ToDisplayField(), AverageMathsScore = scaledScoreModel.AllPupilsAverageMaths.ToDisplayField() }
                ])
        };
    }

    private static ScaledScoresViewModel GetScaledScoresViewModel(string column1Title, List<ScaledScoresDetailViewModel> scaledScoresDetailViewModels)
    {
        return new ScaledScoresViewModel
        {
            Column1Title = column1Title,
            Rows = scaledScoresDetailViewModels.Select(a =>
                    new ScaledScoresDetailViewModel
                    {
                        RowTitle = a.RowTitle,
                        AverageMathsScore = a.AverageMathsScore,
                        AverageReadingScore = a.AverageReadingScore
                    })
        };
    }
}