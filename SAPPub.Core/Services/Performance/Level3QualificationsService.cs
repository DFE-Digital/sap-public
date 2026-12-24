using SAPPub.Core.Entities;
using SAPPub.Core.Entities.KS4.Performance;
using SAPPub.Core.Entities.Performance;
using SAPPub.Core.Enums;
using SAPPub.Core.Enums.KS5Qualifications;
using SAPPub.Core.Interfaces.Repositories.Performance;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.Interfaces.Services.Performance;
using SAPPub.Core.ServiceModels.Common;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Core.ValueObjects;

namespace SAPPub.Core.Services.Performance;

public class Level3QualificationsService(
    IEstablishmentService establishmentService,
    IKs5PerformanceRepository ks5PerformanceRepository) : ILevel3QualificationsService
{
    public async Task<Level3QualificationModel> GetLevel3QualificationDetailsAsync(
        string urn,
        Level3 level3Qualification,
        CancellationToken ct = default)
    {
        var establishment = await establishmentService.GetEstablishmentMinimumAsync(urn, ct);
        var establishmentPerformanceTask = ks5PerformanceRepository.GetEstablishmentPerformanceAsync(urn, ct);
        var englandPerformanceTask = ks5PerformanceRepository.GetEnglandPerformanceAsync(ct);
        var laPerformanceTask = ks5PerformanceRepository.GetLaPerformanceAsync(establishment.LAId, ct);

        await Task.WhenAll(establishmentPerformanceTask, englandPerformanceTask, laPerformanceTask);

        var establishmentPerformance = await establishmentPerformanceTask;
        var englandPerformance = await englandPerformanceTask;
        var laPerformance = await laPerformanceTask;

        return new Level3QualificationModel
        {
            Urn = establishment.URN,
            SchoolName = establishment.EstablishmentName,
            LAName = establishment.LAName,
            IsKS2 = establishment.IsKS2,
            IsKS4 = establishment.IsKS4,
            IsKS5 = establishment.IsKS5,
            QualificationType = level3Qualification,
            TotalNoOfStudentCompletedQualification = GetTotalNoOfStudentsCompletedQualification(level3Qualification, establishmentPerformance),
            ProgressScore = GetProgressScoreModel(level3Qualification, establishmentPerformance, englandPerformance),
            AverageResult = GetAverageResultModel(level3Qualification, establishmentPerformance, laPerformance, englandPerformance),
            AdditionalData = GetAdditionalData(level3Qualification, establishmentPerformance, laPerformance, englandPerformance),
            AdvancedLevelMathsQualificationData = AdvancedLevelMathsQualificationData(level3Qualification, establishmentPerformance, laPerformance, englandPerformance),
            DisadvantagedStudentsData = GetDisadvantagedStudentsData(level3Qualification, establishmentPerformance, laPerformance, englandPerformance),
            NonDisadvantagedStudentsData = GetNonDisadvantagedStudentsData(level3Qualification, laPerformance, englandPerformance),
            RetainedAndAssessedData = GetRetainedAndAssessedMeasures(level3Qualification, establishmentPerformance, laPerformance, englandPerformance)
        };
    }

    private static CodedDouble GetTotalNoOfStudentsCompletedQualification(
        Level3 level3Qualification,
        KS5EstablishmentPerformance establishmentPerformance)
    {
        return level3Qualification switch
        {
            Level3.ALevel => establishmentPerformance.TALLPUP_ALEV_1618_Est_Current_Num_Coded,
            Level3.Academic => establishmentPerformance.TALLPUP_ACAD_1618_Est_Current_Num_Coded,
            Level3.AppliedGeneral => establishmentPerformance.TALLPUP_AGEN_Est_Current_Num_Coded,
            Level3.TechLevel => establishmentPerformance.TALLPUP_TECHLEV_Est_Current_Num_Coded,
            Level3.TLevel => establishmentPerformance.TALLPUP_TLEV_Est_Current_Num_Coded,
            _ => CodedDouble.Empty,
        };
    }

    private static ProgressScoreModel GetProgressScoreModel(
        Level3 level3Qualification,
        KS5EstablishmentPerformance establishmentPerformance,
        KS5EnglandPerformance englandPerformance)
    {
        var bandingRating = level3Qualification switch
        {
            Level3.ALevel => establishmentPerformance.PROGRESS_BAND_ALEV_Est_Current,
            Level3.Academic => establishmentPerformance.PROGRESS_BAND_ACAD_Est_Current,
            Level3.AppliedGeneral => establishmentPerformance.PROGRESS_BAND_AGEN_Est_Current,
            Level3.TechLevel => establishmentPerformance.PROGRESS_BAND_TECHLEV_Est_Current,
            _ => CodedString.Empty,
        };
        var bandingDescriptions = level3Qualification switch
        {
            Level3.ALevel => new ProgressBandingDescriptions(
                WellAboveAverage: englandPerformance.ProgBand_Alev_Band1_Eng_Current_Desc,
                AboveAverage: englandPerformance.ProgBand_Alev_Band2_Eng_Current_Desc,
                Average: englandPerformance.ProgBand_Alev_Band3_Eng_Current_Desc,
                BelowAverage: englandPerformance.ProgBand_Alev_Band4_Eng_Current_Desc,
                WellBelowAverage: englandPerformance.ProgBand_Alev_Band5_Eng_Current_Desc),
            Level3.Academic => new ProgressBandingDescriptions(
                WellAboveAverage: englandPerformance.ProgBand_Acad_Band1_Eng_Current_Desc,
                AboveAverage: englandPerformance.ProgBand_Acad_Band2_Eng_Current_Desc,
                Average: englandPerformance.ProgBand_Acad_Band3_Eng_Current_Desc,
                BelowAverage: englandPerformance.ProgBand_Acad_Band4_Eng_Current_Desc,
                WellBelowAverage: englandPerformance.ProgBand_Acad_Band5_Eng_Current_Desc),
            Level3.AppliedGeneral => new ProgressBandingDescriptions(
                WellAboveAverage: englandPerformance.ProgBand_Agen_Band1_Eng_Current_Desc,
                AboveAverage: englandPerformance.ProgBand_Agen_Band2_Eng_Current_Desc,
                Average: englandPerformance.ProgBand_Agen_Band3_Eng_Current_Desc,
                BelowAverage: englandPerformance.ProgBand_Agen_Band4_Eng_Current_Desc,
                WellBelowAverage: englandPerformance.ProgBand_Agen_Band5_Eng_Current_Desc),
            Level3.TechLevel => new ProgressBandingDescriptions(
                WellAboveAverage: englandPerformance.ProgBand_TECHLEV_Band1_Eng_Current_Desc,
                AboveAverage: englandPerformance.ProgBand_TECHLEV_Band2_Eng_Current_Desc,
                Average: englandPerformance.ProgBand_TECHLEV_Band3_Eng_Current_Desc,
                BelowAverage: englandPerformance.ProgBand_TECHLEV_Band4_Eng_Current_Desc,
                WellBelowAverage: englandPerformance.ProgBand_TECHLEV_Band5_Eng_Current_Desc),
            _ => ProgressBandingDescriptions.Empty,
        };

        var bandingPercentages = level3Qualification switch
        {
            Level3.ALevel =>
            [
                englandPerformance.ProgBand_Alev_Band1_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Alev_Band2_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Alev_Band3_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Alev_Band4_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Alev_Band5_Eng_Current_Pct_Coded
            ],
            Level3.Academic =>
            [
                englandPerformance.ProgBand_Acad_Band1_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Acad_Band2_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Acad_Band3_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Acad_Band4_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Acad_Band5_Eng_Current_Pct_Coded
            ],
            Level3.AppliedGeneral =>
            [
                englandPerformance.ProgBand_Agen_Band1_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Agen_Band2_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Agen_Band3_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Agen_Band4_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_Agen_Band5_Eng_Current_Pct_Coded
            ],
            Level3.TechLevel =>
            [
                englandPerformance.ProgBand_TECHLEV_Band1_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_TECHLEV_Band2_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_TECHLEV_Band3_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_TECHLEV_Band4_Eng_Current_Pct_Coded,
                englandPerformance.ProgBand_TECHLEV_Band5_Eng_Current_Pct_Coded
            ],
            _ => Array.Empty<CodedDouble>(),
        };

        return new ProgressScoreModel
        {
            Score = level3Qualification switch
            {
                Level3.ALevel => establishmentPerformance.VA_INS_ALEV_Est_Current_Num_Coded,
                Level3.Academic => establishmentPerformance.VA_INS_ACAD_Est_Current_Num_Coded,
                Level3.AppliedGeneral => establishmentPerformance.VA_INS_AGEN_Est_Current_Num_Coded,
                Level3.TechLevel => establishmentPerformance.VA_INS_TECHLEV_Est_Current_Num_Coded,
                _ => CodedDouble.Empty,
            },
            BandingRating = bandingRating,
            ScoreByYear = new RelativeYearValues<CodedDouble>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.VA_INS_ALEV_Est_Current_Num_Coded,
                    Level3.Academic => establishmentPerformance.VA_INS_ACAD_Est_Current_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.VA_INS_AGEN_Est_Current_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.VA_INS_TECHLEV_Est_Current_Num_Coded,
                    Level3.TLevel => establishmentPerformance.VA_INS_TLEV_Est_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.VA_INS_ALEV_Est_Previous_Num_Coded,
                    Level3.Academic => establishmentPerformance.VA_INS_ACAD_Est_Previous_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.VA_INS_AGEN_Est_Previous_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.VA_INS_TECHLEV_Est_Previous_Num_Coded,
                    Level3.TLevel => establishmentPerformance.VA_INS_TLEV_Est_Previous_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.VA_INS_ALEV_Est_Previous2_Num_Coded,
                    Level3.Academic => establishmentPerformance.VA_INS_ACAD_Est_Previous2_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.VA_INS_AGEN_Est_Previous2_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.VA_INS_TECHLEV_Est_Previous2_Num_Coded,
                    Level3.TLevel => establishmentPerformance.VA_INS_TLEV_Est_Previous2_Num_Coded,
                    _ => CodedDouble.Empty,
                },
            },
            BandingRatingByYear = new RelativeYearValues<CodedString>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.TLevel => establishmentPerformance.PROGRESS_BAND_TLEV_Est_Current,
                    _ => bandingRating,
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.PROGRESS_BAND_ALEV_Est_Previous,
                    Level3.Academic => establishmentPerformance.PROGRESS_BAND_ACAD_Est_Previous,
                    Level3.AppliedGeneral => establishmentPerformance.PROGRESS_BAND_AGEN_Est_Previous,
                    Level3.TechLevel => establishmentPerformance.PROGRESS_BAND_TECHLEV_Est_Previous,
                    Level3.TLevel => establishmentPerformance.PROGRESS_BAND_TLEV_Est_Previous,
                    _ => CodedString.Empty,
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.PROGRESS_BAND_ALEV_Est_Previous2,
                    Level3.Academic => establishmentPerformance.PROGRESS_BAND_ACAD_Est_Previous2,
                    Level3.AppliedGeneral => establishmentPerformance.PROGRESS_BAND_AGEN_Est_Previous2,
                    Level3.TechLevel => establishmentPerformance.PROGRESS_BAND_TECHLEV_Est_Previous2,
                    Level3.TLevel => establishmentPerformance.PROGRESS_BAND_TLEV_Est_Previous2,
                    _ => CodedString.Empty,
                },
            },
            EnglandAverageScoreByYear = new RelativeYearValues<CodedDouble>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.VA_INS_ALEV_Eng_Current_Num_Coded,
                    Level3.Academic => englandPerformance.VA_INS_ACAD_Eng_Current_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.VA_INS_AGEN_Eng_Current_Num_Coded,
                    Level3.TechLevel => englandPerformance.VA_INS_TECHLEV_Eng_Current_Num_Coded,
                    Level3.TLevel => englandPerformance.VA_INS_TLEV_Eng_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.VA_INS_ALEV_Eng_Previous_Num_Coded,
                    Level3.Academic => englandPerformance.VA_INS_ACAD_Eng_Previous_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.VA_INS_AGEN_Eng_Previous_Num_Coded,
                    Level3.TechLevel => englandPerformance.VA_INS_TECHLEV_Eng_Previous_Num_Coded,
                    Level3.TLevel => englandPerformance.VA_INS_TLEV_Eng_Previous_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.VA_INS_ALEV_Eng_Previous2_Num_Coded,
                    Level3.Academic => englandPerformance.VA_INS_ACAD_Eng_Previous2_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.VA_INS_AGEN_Eng_Previous2_Num_Coded,
                    Level3.TechLevel => englandPerformance.VA_INS_TECHLEV_Eng_Previous2_Num_Coded,
                    Level3.TLevel => englandPerformance.VA_INS_TLEV_Eng_Previous2_Num_Coded,
                    _ => CodedDouble.Empty,
                },
            },
            ProgressSignificance = new RelativeYearValues<CodedString>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.PROGRESS_SIGNIFICANCE_ALEV_Est_Current,
                    Level3.Academic => establishmentPerformance.PROGRESS_SIGNIFICANCE_ACAD_Est_Current,
                    Level3.AppliedGeneral => establishmentPerformance.PROGRESS_SIGNIFICANCE_AGEN_Est_Current,
                    Level3.TechLevel => establishmentPerformance.PROGRESS_SIGNIFICANCE_TECHLEV_Est_Current,
                    _ => CodedString.Empty,
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.PROGRESS_SIGNIFICANCE_ALEV_Est_Previous,
                    Level3.Academic => establishmentPerformance.PROGRESS_SIGNIFICANCE_ACAD_Est_Previous,
                    Level3.AppliedGeneral => establishmentPerformance.PROGRESS_SIGNIFICANCE_AGEN_Est_Previous,
                    Level3.TechLevel => establishmentPerformance.PROGRESS_SIGNIFICANCE_TECHLEV_Est_Previous,
                    _ => CodedString.Empty,
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.PROGRESS_SIGNIFICANCE_ALEV_Est_Previous2,
                    Level3.Academic => establishmentPerformance.PROGRESS_SIGNIFICANCE_ACAD_Est_Previous2,
                    Level3.AppliedGeneral => establishmentPerformance.PROGRESS_SIGNIFICANCE_AGEN_Est_Previous2,
                    Level3.TechLevel => establishmentPerformance.PROGRESS_SIGNIFICANCE_TECHLEV_Est_Previous2,
                    _ => CodedString.Empty,
                },
            },
            ConfidenceLevelUpper = level3Qualification switch
            {
                Level3.ALevel => establishmentPerformance.UCI_INS_ALEV_Est_Current_Num_Coded,
                Level3.Academic => establishmentPerformance.UCI_INS_ACAD_Est_Current_Num_Coded,
                Level3.AppliedGeneral => establishmentPerformance.UCI_INS_AGEN_Est_Current_Num_Coded,
                Level3.TechLevel => establishmentPerformance.UCI_INS_TECHLEV_Est_Current_Num_Coded,
                _ => CodedDouble.Empty,
            },
            ConfidenceLevelLower = level3Qualification switch
            {
                Level3.ALevel => establishmentPerformance.LCI_INS_ALEV_Est_Current_Num_Coded,
                Level3.Academic => establishmentPerformance.LCI_INS_ACAD_Est_Current_Num_Coded,
                Level3.AppliedGeneral => establishmentPerformance.LCI_INS_AGEN_Est_Current_Num_Coded,
                Level3.TechLevel => establishmentPerformance.LCI_INS_TECHLEV_Est_Current_Num_Coded,
                _ => CodedDouble.Empty,
            },
            EnglandAverageScore = level3Qualification switch
            {
                Level3.ALevel => englandPerformance.VA_INS_ALEV_Eng_Current_Num_Coded,
                Level3.Academic => englandPerformance.VA_INS_ACAD_Eng_Current_Num_Coded,
                Level3.AppliedGeneral => englandPerformance.VA_INS_AGEN_Eng_Current_Num_Coded,
                Level3.TechLevel => englandPerformance.VA_INS_TECHLEV_Eng_Current_Num_Coded,
                _ => CodedDouble.Empty,
            },
            BandingContextDescription = bandingRating.Value.GetBandingDescription(bandingDescriptions),
            ProgressBandingPercentages = bandingPercentages
        };
    }

    private static AverageResultModel GetAverageResultModel(
        Level3 level3Qualification,
        KS5EstablishmentPerformance establishmentPerformance,        
        KS5LAPerformance laPerformance,
        KS5EnglandPerformance englandPerformance)
    {
        return new AverageResultModel
        {
            NumberOfStudents = new RelativeYearValues<CodedDouble> 
            { 
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.TALLPUP_ALEV_1618_Est_Current_Num_Coded,
                    Level3.Academic => establishmentPerformance.TALLPUP_ACAD_1618_Est_Current_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.TALLPUP_AGEN_Est_Current_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.TALLPUP_TECHLEV_Est_Current_Num_Coded,
                    Level3.TLevel => establishmentPerformance.TALLPUP_TLEV_Est_Current_Num_Coded,
                    _ => CodedDouble.Empty
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.TALLPUP_ALEV_1618_Est_Previous_Num_Coded,
                    Level3.Academic => establishmentPerformance.TALLPUP_ACAD_1618_Est_Previous_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.TALLPUP_AGEN_Est_Previous_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.TALLPUP_TECHLEV_Est_Previous_Num_Coded,
                    Level3.TLevel => establishmentPerformance.TALLPUP_TLEV_Est_Previous_Num_Coded,
                    _ => CodedDouble.Empty
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.TALLPUP_ALEV_1618_Est_Previous2_Num_Coded,
                    Level3.Academic => establishmentPerformance.TALLPUP_ACAD_1618_Est_Previous2_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.TALLPUP_AGEN_Est_Previous2_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.TALLPUP_TECHLEV_Est_Previous2_Num_Coded,
                    Level3.TLevel => establishmentPerformance.TALLPUP_TLEV_Est_Previous2_Num_Coded,
                    _ => CodedDouble.Empty
                }
            },
            Establishment = new RelativeYearValues<PerformanceResult>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel =>  MapPerformanceResult(establishmentPerformance.TALLPPEGRD_ALEV_1618_Est_Current, establishmentPerformance.TALLPPE_ALEV_1618_Est_Current_Num_Coded),
                    Level3.Academic => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_ACAD_1618_Est_Current, establishmentPerformance.TALLPPE_ACAD_1618_Est_Current_Num_Coded),
                    Level3.AppliedGeneral => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_AGEN_Est_Current, establishmentPerformance.TALLPPE_AGEN_Est_Current_Num_Coded),
                    Level3.TechLevel => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_TECHLEV_Est_Current, establishmentPerformance.TALLPPE_TECHLEV_Est_Current_Num_Coded),
                    Level3.TLevel => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_TLEV_Est_Current, establishmentPerformance.TALLPPE_TLEV_Est_Current_Num_Coded),
                    _ => MapPerformanceResult(CodedString.Empty, CodedDouble.Empty),
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_ALEV_1618_Est_Previous, establishmentPerformance.TALLPPE_ALEV_1618_Est_Previous_Num_Coded),
                    Level3.Academic => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_ACAD_1618_Est_Previous, establishmentPerformance.TALLPPE_ACAD_1618_Est_Previous_Num_Coded),
                    Level3.AppliedGeneral => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_AGEN_Est_Previous, establishmentPerformance.TALLPPE_AGEN_Est_Previous_Num_Coded),
                    Level3.TechLevel => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_TECHLEV_Est_Previous, establishmentPerformance.TALLPPE_TECHLEV_Est_Previous_Num_Coded),
                    Level3.TLevel => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_TLEV_Est_Previous, establishmentPerformance.TALLPPE_TLEV_Est_Previous_Num_Coded),
                    _ => MapPerformanceResult(CodedString.Empty, CodedDouble.Empty),
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_ALEV_1618_Est_Previous2, establishmentPerformance.TALLPPE_ALEV_1618_Est_Previous2_Num_Coded),
                    Level3.Academic => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_ACAD_1618_Est_Previous2, establishmentPerformance.TALLPPE_ACAD_1618_Est_Previous2_Num_Coded),
                    Level3.AppliedGeneral => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_AGEN_Est_Previous2, establishmentPerformance.TALLPPE_AGEN_Est_Previous2_Num_Coded),
                    Level3.TechLevel => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_TECHLEV_Est_Previous2, establishmentPerformance.TALLPPE_TECHLEV_Est_Previous2_Num_Coded),
                    Level3.TLevel => MapPerformanceResult(establishmentPerformance.TALLPPEGRD_TLEV_Est_Previous2, establishmentPerformance.TALLPPE_TLEV_Est_Previous2_Num_Coded),
                    _ => MapPerformanceResult(CodedString.Empty, CodedDouble.Empty),
                }
            },
            LocalAuthority = new RelativeYearValues<PerformanceResult>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel => MapPerformanceResult(laPerformance.TALLPPEGRD_ALEV_1618_LA_Current, laPerformance.TALLPPE_ALEV_1618_LA_Current_Num_Coded),
                    Level3.Academic => MapPerformanceResult(laPerformance.TALLPPEGRD_ACAD_1618_LA_Current, laPerformance.TALLPPE_ACAD_1618_LA_Current_Num_Coded),
                    Level3.AppliedGeneral => MapPerformanceResult(laPerformance.TALLPPEGRD_AGEN_LA_Current, laPerformance.TALLPPE_AGEN_LA_Current_Num_Coded),
                    Level3.TechLevel => MapPerformanceResult(laPerformance.TALLPPEGRD_TECHLEV_LA_Current, laPerformance.TALLPPE_TECHLEV_LA_Current_Num_Coded),
                    Level3.TLevel => MapPerformanceResult(laPerformance.TALLPPEGRD_TLEV_LA_Current, laPerformance.TALLPPE_TLEV_LA_Current_Num_Coded),
                    _ => MapPerformanceResult(CodedString.Empty, CodedDouble.Empty),
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => MapPerformanceResult(laPerformance.TALLPPEGRD_ALEV_1618_LA_Previous, laPerformance.TALLPPE_ALEV_1618_LA_Previous_Num_Coded),
                    Level3.Academic => MapPerformanceResult(laPerformance.TALLPPEGRD_ACAD_1618_LA_Previous, laPerformance.TALLPPE_ACAD_1618_LA_Previous_Num_Coded),
                    Level3.AppliedGeneral => MapPerformanceResult(laPerformance.TALLPPEGRD_AGEN_LA_Previous, laPerformance.TALLPPE_AGEN_LA_Previous_Num_Coded),
                    Level3.TechLevel => MapPerformanceResult(laPerformance.TALLPPEGRD_TECHLEV_LA_Previous, laPerformance.TALLPPE_TECHLEV_LA_Previous_Num_Coded),
                    Level3.TLevel => MapPerformanceResult(laPerformance.TALLPPEGRD_TLEV_LA_Previous, laPerformance.TALLPPE_TLEV_LA_Previous_Num_Coded),
                    _ => MapPerformanceResult(CodedString.Empty, CodedDouble.Empty),
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => MapPerformanceResult(laPerformance.TALLPPEGRD_ALEV_1618_LA_Previous2, laPerformance.TALLPPE_ALEV_1618_LA_Previous2_Num_Coded),
                    Level3.Academic => MapPerformanceResult(laPerformance.TALLPPEGRD_ACAD_1618_LA_Previous2, laPerformance.TALLPPE_ACAD_1618_LA_Previous2_Num_Coded),
                    Level3.AppliedGeneral => MapPerformanceResult(laPerformance.TALLPPEGRD_AGEN_LA_Previous2, laPerformance.TALLPPE_AGEN_LA_Previous2_Num_Coded),
                    Level3.TechLevel => MapPerformanceResult(laPerformance.TALLPPEGRD_TECHLEV_LA_Previous2, laPerformance.TALLPPE_TECHLEV_LA_Previous2_Num_Coded),
                    Level3.TLevel => MapPerformanceResult(laPerformance.TALLPPEGRD_TLEV_LA_Previous2, laPerformance.TALLPPE_TLEV_LA_Previous2_Num_Coded),
                    _ => MapPerformanceResult(CodedString.Empty, CodedDouble.Empty),
                }
            },
            England = new RelativeYearValues<PerformanceResult>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel => MapPerformanceResult(englandPerformance.TALLPPEGRD_ALEV_1618_Eng_Current, englandPerformance.TALLPPE_ALEV_1618_Eng_Current_Num_Coded),
                    Level3.Academic => MapPerformanceResult(englandPerformance.TALLPPEGRD_ACAD_1618_Eng_Current, englandPerformance.TALLPPE_ACAD_1618_Eng_Current_Num_Coded),
                    Level3.AppliedGeneral => MapPerformanceResult(englandPerformance.TALLPPEGRD_AGEN_Eng_Current, englandPerformance.TALLPPE_AGEN_Eng_Current_Num_Coded),
                    Level3.TechLevel => MapPerformanceResult(englandPerformance.TALLPPEGRD_TECHLEV_Eng_Current, englandPerformance.TALLPPE_TECHLEV_Eng_Current_Num_Coded),
                    Level3.TLevel => MapPerformanceResult(englandPerformance.TALLPPEGRD_TLEV_Eng_Current, englandPerformance.TALLPPE_TLEV_Eng_Current_Num_Coded),
                    _ => MapPerformanceResult(CodedString.Empty, CodedDouble.Empty)
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => MapPerformanceResult(englandPerformance.TALLPPEGRD_ALEV_1618_Eng_Previous, englandPerformance.TALLPPE_ALEV_1618_Eng_Previous_Num_Coded),
                    Level3.Academic => MapPerformanceResult(englandPerformance.TALLPPEGRD_ACAD_1618_Eng_Previous, englandPerformance.TALLPPE_ACAD_1618_Eng_Previous_Num_Coded),
                    Level3.AppliedGeneral => MapPerformanceResult(englandPerformance.TALLPPEGRD_AGEN_Eng_Previous, englandPerformance.TALLPPE_AGEN_Eng_Previous_Num_Coded),
                    Level3.TechLevel => MapPerformanceResult(englandPerformance.TALLPPEGRD_TECHLEV_Eng_Previous, englandPerformance.TALLPPE_TECHLEV_Eng_Previous_Num_Coded),
                    Level3.TLevel => MapPerformanceResult(englandPerformance.TALLPPEGRD_TLEV_Eng_Previous, englandPerformance.TALLPPE_TLEV_Eng_Previous_Num_Coded),
                    _ => MapPerformanceResult(CodedString.Empty, CodedDouble.Empty)
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => MapPerformanceResult(englandPerformance.TALLPPEGRD_ALEV_1618_Eng_Previous2, englandPerformance.TALLPPE_ALEV_1618_Eng_Previous2_Num_Coded),
                    Level3.Academic => MapPerformanceResult(englandPerformance.TALLPPEGRD_ACAD_1618_Eng_Previous2, englandPerformance.TALLPPE_ACAD_1618_Eng_Previous2_Num_Coded),
                    Level3.AppliedGeneral => MapPerformanceResult(englandPerformance.TALLPPEGRD_AGEN_Eng_Previous2, englandPerformance.TALLPPE_AGEN_Eng_Previous2_Num_Coded),
                    Level3.TechLevel => MapPerformanceResult(englandPerformance.TALLPPEGRD_TECHLEV_Eng_Previous2, englandPerformance.TALLPPE_TECHLEV_Eng_Previous2_Num_Coded),
                    Level3.TLevel => MapPerformanceResult(englandPerformance.TALLPPEGRD_TLEV_Eng_Previous2, englandPerformance.TALLPPE_TLEV_Eng_Previous2_Num_Coded),
                    _ => MapPerformanceResult(CodedString.Empty, CodedDouble.Empty)
                }
            }
        };
    }

    private static PerformanceResult MapPerformanceResult(CodedString grade, CodedDouble points)
    {
        return new PerformanceResult
        {
            Grade = grade,
            Points = points
        };
    }

    private static AdditionalDataModel? GetAdditionalData(
        Level3 level3Qualification,
        KS5EstablishmentPerformance establishmentPerformance,        
        KS5LAPerformance laPerformance,
        KS5EnglandPerformance englandPerformance)
    {
        if (level3Qualification != Level3.ALevel)
            return null;

        return new AdditionalDataModel
        {
            TotalNoOfStudentsIncludedInThisMeasure = establishmentPerformance.TINCLUDE_B3_Est_Current_Num_Coded,
            Establishment = new PerformanceResult
            {
                Points = establishmentPerformance.TB3PTSE_Est_Current_Num_Coded,
                Grade = establishmentPerformance.TB3PTSE_GRD_Est_Current,
            },
            LocalAuthority = new PerformanceResult
            {
                Points = laPerformance.TB3PTSE_LA_Current_Num_Coded,
                Grade = laPerformance.TB3PTSE_GRD_LA_Current,
            },
            England = new PerformanceResult
            {
                Points = englandPerformance.TB3PTSE_Eng_Current_Num_Coded,
                Grade = englandPerformance.TB3PTSE_GRD_Eng_Current,
            }
        };
    }

    private static SimpleCodedDoubleTableModel? AdvancedLevelMathsQualificationData(
        Level3 level3Qualification,
        KS5EstablishmentPerformance establishmentPerformance,        
        KS5LAPerformance laPerformance,
        KS5EnglandPerformance englandPerformance)
    {
        if (level3Qualification != Level3.Academic)
            return null;

        return new SimpleCodedDoubleTableModel
        {
            SchoolOrCollege = establishmentPerformance.L3M_PER_Est_Current_Pct_Coded,
            LocalAuthority = laPerformance.L3M_PER_LA_Current_Pct_Coded,
            England = englandPerformance.L3M_PER_Eng_Current_Pct_Coded
        };
    }

    public static RetainedAndAssessedModel GetRetainedAndAssessedMeasures(
        Level3 level3Qualification,
        KS5EstablishmentPerformance establishmentPerformance,
        KS5LAPerformance laPerformance,
        KS5EnglandPerformance englandPerformance)
    {
        return new RetainedAndAssessedModel
        {
            NumberOfStudents = new RelativeYearValues<CodedDouble>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.T_INSCOPE_ALEV_RET_Est_Current_Num_Coded,
                    Level3.Academic => establishmentPerformance.T_INSCOPE_ACAD_RET_Est_Current_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.T_INSCOPE_AGEN_RET_Est_Current_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.T_INSCOPE_TECHLEV_RET_Est_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                PreviousYear = CodedDouble.Empty,
                TwoYearsAgo = CodedDouble.Empty,
            },
            EstablishmentAll = new RelativeYearValues<CodedDouble>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.PT_RET_ASSESSED_ALEV_Est_Current_Pct_Coded,
                    Level3.Academic => establishmentPerformance.PT_RET_ASSESSED_ACAD_Est_Current_Pct_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.PT_RET_ASSESSED_AGEN_Est_Current_Pct_Coded,
                    Level3.TechLevel => establishmentPerformance.PT_RET_ASSESSED_TECHLEV_Est_Current_Pct_Coded,
                    _ => CodedDouble.Empty,
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.PT_RET_ASSESSED_ALEV_Est_Previous_Pct_Coded,
                    Level3.Academic => establishmentPerformance.PT_RET_ASSESSED_ACAD_Est_Previous_Pct_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.PT_RET_ASSESSED_AGEN_Est_Previous_Pct_Coded,
                    Level3.TechLevel => establishmentPerformance.PT_RET_ASSESSED_TECHLEV_Est_Previous_Pct_Coded,
                    _ => CodedDouble.Empty,
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.PT_RET_ASSESSED_ALEV_Est_Previous2_Pct_Coded,
                    Level3.Academic => establishmentPerformance.PT_RET_ASSESSED_ACAD_Est_Previous2_Pct_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.PT_RET_ASSESSED_AGEN_Est_Previous2_Pct_Coded,
                    Level3.TechLevel => establishmentPerformance.PT_RET_ASSESSED_TECHLEV_Est_Previous2_Pct_Coded,
                    _ => CodedDouble.Empty,
                },
            },
            LocalAuthorityAll = new RelativeYearValues<CodedDouble>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.PT_RET_ASSESSED_ALEV_LA_Current_Pct_Coded,
                    Level3.Academic => laPerformance.PT_RET_ASSESSED_ACAD_LA_Current_Pct_Coded,
                    Level3.AppliedGeneral => laPerformance.PT_RET_ASSESSED_AGEN_LA_Current_Pct_Coded,
                    Level3.TechLevel => laPerformance.PT_RET_ASSESSED_TECHLEV_LA_Current_Pct_Coded,
                    _ => CodedDouble.Empty,
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.PT_RET_ASSESSED_ALEV_LA_Previous_Pct_Coded,
                    Level3.Academic => laPerformance.PT_RET_ASSESSED_ACAD_LA_Previous_Pct_Coded,
                    Level3.AppliedGeneral => laPerformance.PT_RET_ASSESSED_AGEN_LA_Previous_Pct_Coded,
                    Level3.TechLevel => laPerformance.PT_RET_ASSESSED_TECHLEV_LA_Previous_Pct_Coded,
                    _ => CodedDouble.Empty,
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.PT_RET_ASSESSED_ALEV_LA_Previous2_Pct_Coded,
                    Level3.Academic => laPerformance.PT_RET_ASSESSED_ACAD_LA_Previous2_Pct_Coded,
                    Level3.AppliedGeneral => laPerformance.PT_RET_ASSESSED_AGEN_LA_Previous2_Pct_Coded,
                    Level3.TechLevel => laPerformance.PT_RET_ASSESSED_TECHLEV_LA_Previous2_Pct_Coded,
                    _ => CodedDouble.Empty,
                },
            },
            EnglandAll = new RelativeYearValues<CodedDouble>
            {
                CurrentYear = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.PT_RET_ASSESSED_ALEV_Eng_Current_Pct_Coded,
                    Level3.Academic => englandPerformance.PT_RET_ASSESSED_ACAD_Eng_Current_Pct_Coded,
                    Level3.AppliedGeneral => englandPerformance.PT_RET_ASSESSED_AGEN_Eng_Current_Pct_Coded,
                    Level3.TechLevel => englandPerformance.PT_RET_ASSESSED_TECHLEV_Eng_Current_Pct_Coded,
                    _ => CodedDouble.Empty,
                },
                PreviousYear = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.PT_RET_ASSESSED_ALEV_Eng_Previous_Pct_Coded,
                    Level3.Academic => englandPerformance.PT_RET_ASSESSED_ACAD_Eng_Previous_Pct_Coded,
                    Level3.AppliedGeneral => englandPerformance.PT_RET_ASSESSED_AGEN_Eng_Previous_Pct_Coded,
                    Level3.TechLevel => englandPerformance.PT_RET_ASSESSED_TECHLEV_Eng_Previous_Pct_Coded,
                    _ => CodedDouble.Empty,
                },
                TwoYearsAgo = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.PT_RET_ASSESSED_ALEV_Eng_Previous2_Pct_Coded,
                    Level3.Academic => englandPerformance.PT_RET_ASSESSED_ACAD_Eng_Previous2_Pct_Coded,
                    Level3.AppliedGeneral => englandPerformance.PT_RET_ASSESSED_AGEN_Eng_Previous2_Pct_Coded,
                    Level3.TechLevel => englandPerformance.PT_RET_ASSESSED_TECHLEV_Eng_Previous2_Pct_Coded,
                    _ => CodedDouble.Empty,
                },
            },
        };
    }    

    private static PerformanceSummaryModel GetDisadvantagedStudentsData(
        Level3 level3Qualification,
        KS5EstablishmentPerformance establishmentPerformance,
        KS5LAPerformance laPerformance,
        KS5EnglandPerformance englandPerformance)
    {
        return new PerformanceSummaryModel
        {
            Establishment = new PerformanceData
            {
                NumberOfStudents = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.TALLPUP_ALEV_1618_DIS_Est_Current_Num_Coded,
                    Level3.Academic => establishmentPerformance.TALLPUP_ACAD_1618_DIS_Est_Current_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.TALLPUP_AGEN_DIS_Est_Current_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.TALLPUP_TECHLEV_DIS_Est_Current_Num_Coded,
                    Level3.TLevel => establishmentPerformance.TALLPUP_TLEV_DIS_Est_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ProgressScore = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.VA_INS_ALEV_DIS_Est_Current_Num_Coded,
                    Level3.Academic => establishmentPerformance.VA_INS_ACAD_DIS_Est_Current_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.VA_INS_AGEN_DIS_Est_Current_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.VA_INS_TECHLEV_DIS_Est_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ConfidenceLevelUpper = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.UCI_INS_ALEV_DIS_Est_Current_Num_Coded,
                    Level3.Academic => establishmentPerformance.UCI_INS_ACAD_DIS_Est_Current_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.UCI_INS_AGEN_DIS_Est_Current_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.UCI_INS_TECHLEV_DIS_Est_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ConfidenceLevelLower = level3Qualification switch
                {
                    Level3.ALevel => establishmentPerformance.LCI_INS_ALEV_DIS_Est_Current_Num_Coded,
                    Level3.Academic => establishmentPerformance.LCI_INS_ACAD_DIS_Est_Current_Num_Coded,
                    Level3.AppliedGeneral => establishmentPerformance.LCI_INS_AGEN_DIS_Est_Current_Num_Coded,
                    Level3.TechLevel => establishmentPerformance.LCI_INS_TECHLEV_DIS_Est_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                Result = new PerformanceResult
                {
                    Points = level3Qualification switch
                    {
                        Level3.ALevel => establishmentPerformance.TALLPPE_ALEV_1618_DIS_Est_Current_Num_Coded,
                        Level3.Academic => establishmentPerformance.TALLPPE_ACAD_1618_DIS_Est_Current_Num_Coded,
                        Level3.AppliedGeneral => establishmentPerformance.TALLPPE_AGEN_DIS_Est_Current_Num_Coded,
                        Level3.TechLevel => establishmentPerformance.TALLPPE_TECHLEV_DIS_Est_Current_Num_Coded,
                        Level3.TLevel => establishmentPerformance.TALLPPE_TLEV_DIS_Est_Current_Num_Coded,
                        _ => CodedDouble.Empty,
                    },
                    Grade = level3Qualification switch
                    {
                        Level3.ALevel => establishmentPerformance.TALLPPEGRD_ALEV_DIS_Est_Current,
                        Level3.Academic => establishmentPerformance.TALLPPEGRD_ACAD_DIS_Est_Current,
                        Level3.AppliedGeneral => establishmentPerformance.TALLPPEGRD_AGEN_DIS_Est_Current,
                        Level3.TechLevel => establishmentPerformance.TALLPPEGRD_TECHLEV_DIS_Est_Current,
                        Level3.TLevel => establishmentPerformance.TALLPPEGRD_TLEV_DIS_Est_Current,
                        _ => CodedString.Empty,
                    }
                }
            },
            LocalAuthority = new PerformanceData
            {
                NumberOfStudents = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.TALLPUP_ALEV_1618_DIS_LA_Current_Num_Coded,
                    Level3.Academic => laPerformance.TALLPUP_ACAD_1618_DIS_LA_Current_Num_Coded,
                    Level3.AppliedGeneral => laPerformance.TALLPUP_AGEN_DIS_LA_Current_Num_Coded,
                    Level3.TechLevel => laPerformance.TALLPUP_TECHLEV_DIS_LA_Current_Num_Coded,
                    Level3.TLevel => laPerformance.TALLPUP_TLEV_DIS_LA_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ProgressScore = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.VA_INS_ALEV_DIS_LA_Current_Num_Coded,
                    Level3.Academic => laPerformance.VA_INS_ACAD_DIS_LA_Current_Num_Coded,
                    Level3.AppliedGeneral => laPerformance.VA_INS_AGEN_DIS_LA_Current_Num_Coded,
                    Level3.TechLevel => laPerformance.VA_INS_TECHLEV_DIS_LA_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ConfidenceLevelUpper = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.UCI_INS_ALEV_DIS_LA_Current_Num_Coded,
                    Level3.Academic => laPerformance.UCI_INS_ACAD_DIS_LA_Current_Num_Coded,
                    Level3.AppliedGeneral => laPerformance.UCI_INS_AGEN_DIS_LA_Current_Num_Coded,
                    Level3.TechLevel => laPerformance.UCI_INS_TECHLEV_DIS_LA_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ConfidenceLevelLower = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.LCI_INS_ALEV_DIS_LA_Current_Num_Coded,
                    Level3.Academic => laPerformance.LCI_INS_ACAD_DIS_LA_Current_Num_Coded,
                    Level3.AppliedGeneral => laPerformance.LCI_INS_AGEN_DIS_LA_Current_Num_Coded,
                    Level3.TechLevel => laPerformance.LCI_INS_TECHLEV_DIS_LA_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                Result = new PerformanceResult
                {
                    Points = level3Qualification switch
                    {
                        Level3.ALevel => laPerformance.TALLPPE_ALEV_1618_DIS_LA_Current_Num_Coded,
                        Level3.Academic => laPerformance.TALLPPE_ACAD_1618_DIS_LA_Current_Num_Coded,
                        Level3.AppliedGeneral => laPerformance.TALLPPE_AGEN_DIS_LA_Current_Num_Coded,
                        Level3.TechLevel => laPerformance.TALLPPE_TECHLEV_DIS_LA_Current_Num_Coded,
                        Level3.TLevel => laPerformance.TALLPPE_TLEV_DIS_LA_Current_Num_Coded,
                        _ => CodedDouble.Empty,
                    },
                    Grade = level3Qualification switch
                    {
                        Level3.ALevel => laPerformance.TALLPPEGRD_ALEV_DIS_LA_Current,
                        Level3.Academic => laPerformance.TALLPPEGRD_ACAD_DIS_LA_Current,
                        Level3.AppliedGeneral => laPerformance.TALLPPEGRD_AGEN_DIS_LA_Current,
                        Level3.TechLevel => laPerformance.TALLPPEGRD_TECHLEV_DIS_LA_Current,
                        Level3.TLevel => laPerformance.TALLPPEGRD_TLEV_DIS_LA_Current,
                        _ => CodedString.Empty,
                    }
                }
            },
            England = new PerformanceData
            {
                NumberOfStudents = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.TALLPUP_ALEV_1618_DIS_Eng_Current_Num_Coded,
                    Level3.Academic => englandPerformance.TALLPUP_ACAD_1618_DIS_Eng_Current_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.TALLPUP_AGEN_DIS_Eng_Current_Num_Coded,
                    Level3.TechLevel => englandPerformance.TALLPUP_TECHLEV_DIS_Eng_Current_Num_Coded,
                    Level3.TLevel => englandPerformance.TALLPUP_TLEV_DIS_Eng_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ProgressScore = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.VA_INS_ALEV_DIS_Eng_Current_Num_Coded,
                    Level3.Academic => englandPerformance.VA_INS_ACAD_DIS_Eng_Current_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.VA_INS_AGEN_DIS_Eng_Current_Num_Coded,
                    Level3.TechLevel => englandPerformance.VA_INS_TECHLEV_DIS_Eng_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ConfidenceLevelUpper = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.UCI_INS_ALEV_DIS_Eng_Current_Num_Coded,
                    Level3.Academic => englandPerformance.UCI_INS_ACAD_DIS_Eng_Current_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.UCI_INS_AGEN_DIS_Eng_Current_Num_Coded,
                    Level3.TechLevel => englandPerformance.UCI_INS_TECHLEV_DIS_Eng_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ConfidenceLevelLower = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.LCI_INS_ALEV_DIS_Eng_Current_Num_Coded,
                    Level3.Academic => englandPerformance.LCI_INS_ACAD_DIS_Eng_Current_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.LCI_INS_AGEN_DIS_Eng_Current_Num_Coded,
                    Level3.TechLevel => englandPerformance.LCI_INS_TECHLEV_DIS_Eng_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                Result = new PerformanceResult
                {
                    Points = level3Qualification switch
                    {
                        Level3.ALevel => englandPerformance.TALLPPE_ALEV_1618_DIS_Eng_Current_Num_Coded,
                        Level3.Academic => englandPerformance.TALLPPE_ACAD_1618_DIS_Eng_Current_Num_Coded,
                        Level3.AppliedGeneral => englandPerformance.TALLPPE_AGEN_DIS_Eng_Current_Num_Coded,
                        Level3.TechLevel => englandPerformance.TALLPPE_TECHLEV_DIS_Eng_Current_Num_Coded,
                        Level3.TLevel => englandPerformance.TALLPPE_TLEV_DIS_Eng_Current_Num_Coded,
                        _ => CodedDouble.Empty,
                    },
                    Grade = level3Qualification switch
                    {
                        Level3.ALevel => englandPerformance.TALLPPEGRD_ALEV_DIS_Eng_Current,
                        Level3.Academic => englandPerformance.TALLPPEGRD_ACAD_DIS_Eng_Current,
                        Level3.AppliedGeneral => englandPerformance.TALLPPEGRD_AGEN_DIS_Eng_Current,
                        Level3.TechLevel => englandPerformance.TALLPPEGRD_TECHLEV_DIS_Eng_Current,
                        Level3.TLevel => englandPerformance.TALLPPEGRD_TLEV_DIS_Eng_Current,
                        _ => CodedString.Empty,
                    }
                }
            },
        };
    }

    private static PerformanceSummaryModel GetNonDisadvantagedStudentsData(
        Level3 level3Qualification,
        KS5LAPerformance laPerformance,
        KS5EnglandPerformance englandPerformance)
    {
        return new PerformanceSummaryModel
        {
            LocalAuthority = new PerformanceData
            {
                NumberOfStudents = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.TALLPUP_ALEV_1618_NOTDIS_LA_Current_Num_Coded,
                    Level3.Academic => laPerformance.TALLPUP_ACAD_1618_NOTDIS_LA_Current_Num_Coded,
                    Level3.AppliedGeneral => laPerformance.TALLPUP_AGEN_NOTDIS_LA_Current_Num_Coded,
                    Level3.TechLevel => laPerformance.TALLPUP_TECHLEV_NOTDIS_LA_Current_Num_Coded,
                    Level3.TLevel => laPerformance.TALLPUP_TLEV_NOTDIS_LA_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ProgressScore = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.VA_INS_ALEV_NOTDIS_LA_Current_Num_Coded,
                    Level3.Academic => laPerformance.VA_INS_ACAD_NOTDIS_LA_Current_Num_Coded,
                    Level3.AppliedGeneral => laPerformance.VA_INS_AGEN_NOTDIS_LA_Current_Num_Coded,
                    Level3.TechLevel => laPerformance.VA_INS_TECHLEV_NOTDIS_LA_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ConfidenceLevelUpper = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.UCI_INS_ALEV_NOTDIS_LA_Current_Num_Coded,
                    Level3.Academic => laPerformance.UCI_INS_ACAD_NOTDIS_LA_Current_Num_Coded,
                    Level3.AppliedGeneral => laPerformance.UCI_INS_AGEN_NOTDIS_LA_Current_Num_Coded,
                    Level3.TechLevel => laPerformance.UCI_INS_TECHLEV_NOTDIS_LA_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ConfidenceLevelLower = level3Qualification switch
                {
                    Level3.ALevel => laPerformance.LCI_INS_ALEV_NOTDIS_LA_Current_Num_Coded,
                    Level3.Academic => laPerformance.LCI_INS_ACAD_NOTDIS_LA_Current_Num_Coded,
                    Level3.AppliedGeneral => laPerformance.LCI_INS_AGEN_NOTDIS_LA_Current_Num_Coded,
                    Level3.TechLevel => laPerformance.LCI_INS_TECHLEV_NOTDIS_LA_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                Result = new PerformanceResult
                {
                    Points = level3Qualification switch
                    {
                        Level3.ALevel => laPerformance.TALLPPE_ALEV_1618_NOTDIS_LA_Current_Num_Coded,
                        Level3.Academic => laPerformance.TALLPPE_ACAD_1618_NOTDIS_LA_Current_Num_Coded,
                        Level3.AppliedGeneral => laPerformance.TALLPPE_AGEN_NOTDIS_LA_Current_Num_Coded,
                        Level3.TechLevel => laPerformance.TALLPPE_TECHLEV_NOTDIS_LA_Current_Num_Coded,
                        Level3.TLevel => laPerformance.TALLPPE_TLEV_NOTDIS_LA_Current_Num_Coded,
                        _ => CodedDouble.Empty,
                    },
                    Grade = level3Qualification switch
                    {
                        Level3.ALevel => laPerformance.TALLPPEGRD_ALEV_NOTDIS_LA_Current,
                        Level3.Academic => laPerformance.TALLPPEGRD_ACAD_NOTDIS_LA_Current,
                        Level3.AppliedGeneral => laPerformance.TALLPPEGRD_AGEN_NOTDIS_LA_Current,
                        Level3.TechLevel => laPerformance.TALLPPEGRD_TECHLEV_NOTDIS_LA_Current,
                        Level3.TLevel => laPerformance.TALLPPEGRD_TLEV_NOTDIS_LA_Current,
                        _ => CodedString.Empty,
                    }
                }
            },
            England = new PerformanceData
            {
                NumberOfStudents = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.TALLPUP_ALEV_1618_NOTDIS_Eng_Current_Num_Coded,
                    Level3.Academic => englandPerformance.TALLPUP_ACAD_1618_NOTDIS_Eng_Current_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.TALLPUP_AGEN_NOTDIS_Eng_Current_Num_Coded,
                    Level3.TechLevel => englandPerformance.TALLPUP_TECHLEV_NOTDIS_Eng_Current_Num_Coded,
                    Level3.TLevel => englandPerformance.TALLPUP_TLEV_NOTDIS_Eng_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ProgressScore = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.VA_INS_ALEV_NOTDIS_Eng_Current_Num_Coded,
                    Level3.Academic => englandPerformance.VA_INS_ACAD_NOTDIS_Eng_Current_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.VA_INS_AGEN_NOTDIS_Eng_Current_Num_Coded,
                    Level3.TechLevel => englandPerformance.VA_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ConfidenceLevelUpper = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.UCI_INS_ALEV_NOTDIS_Eng_Current_Num_Coded,
                    Level3.Academic => englandPerformance.UCI_INS_ACAD_NOTDIS_Eng_Current_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.UCI_INS_AGEN_NOTDIS_Eng_Current_Num_Coded,
                    Level3.TechLevel => englandPerformance.UCI_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                ConfidenceLevelLower = level3Qualification switch
                {
                    Level3.ALevel => englandPerformance.LCI_INS_ALEV_NOTDIS_Eng_Current_Num_Coded,
                    Level3.Academic => englandPerformance.LCI_INS_ACAD_NOTDIS_Eng_Current_Num_Coded,
                    Level3.AppliedGeneral => englandPerformance.LCI_INS_AGEN_NOTDIS_Eng_Current_Num_Coded,
                    Level3.TechLevel => englandPerformance.LCI_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded,
                    _ => CodedDouble.Empty,
                },
                Result = new PerformanceResult
                {
                    Points = level3Qualification switch
                    {
                        Level3.ALevel => englandPerformance.TALLPPE_ALEV_1618_NOTDIS_Eng_Current_Num_Coded,
                        Level3.Academic => englandPerformance.TALLPPE_ACAD_1618_NOTDIS_Eng_Current_Num_Coded,
                        Level3.AppliedGeneral => englandPerformance.TALLPPE_AGEN_NOTDIS_Eng_Current_Num_Coded,
                        Level3.TechLevel => englandPerformance.TALLPPE_TECHLEV_NOTDIS_Eng_Current_Num_Coded,
                        Level3.TLevel => englandPerformance.TALLPPE_TLEV_NOTDIS_Eng_Current_Num_Coded,
                        _ => CodedDouble.Empty,
                    },
                    Grade = level3Qualification switch
                    {
                        Level3.ALevel => englandPerformance.TALLPPEGRD_ALEV_NOTDIS_Eng_Current,
                        Level3.Academic => englandPerformance.TALLPPEGRD_ACAD_NOTDIS_Eng_Current,
                        Level3.AppliedGeneral => englandPerformance.TALLPPEGRD_AGEN_NOTDIS_Eng_Current,
                        Level3.TechLevel => englandPerformance.TALLPPEGRD_TECHLEV_NOTDIS_Eng_Current,
                        Level3.TLevel => englandPerformance.TALLPPEGRD_TLEV_NOTDIS_Eng_Current,
                        _ => CodedString.Empty,
                    }
                }
            },
        };
    }
}
