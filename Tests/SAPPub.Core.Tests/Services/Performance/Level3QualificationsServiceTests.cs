using Moq;
using SAPPub.Core.Entities;
using SAPPub.Core.Entities.Performance;
using SAPPub.Core.Enums.KS5Qualifications;
using SAPPub.Core.Interfaces.Repositories.Performance;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.ServiceModels;
using SAPPub.Core.Services.Performance;
using SAPPub.Core.Tests.TestBuilders;
using SAPPub.Core.ValueObjects;

namespace SAPPub.Core.Tests.Services.Performance;

public class Level3QualificationsServiceTests
{
    private readonly Mock<IEstablishmentService> _mockEstablishmentService;
    private readonly Mock<IKs5PerformanceRepository> _mockKs5PerformanceRepository;
    private readonly Level3QualificationsService _service;
    private KS5EstablishmentPerformance _establishmentPerformance = null!;
    private KS5LAPerformance _laPerformance = null!;
    private KS5EnglandPerformance _englandPerformance = null!;

    private readonly EstablishmentMinimumServiceModel fakeEstablishment = new()
    {
        URN = "123456",
        EstablishmentName = "Test Establishment",
        LAName = "Council",
        LAId = "E09000001"
    };

    public Level3QualificationsServiceTests()
    {
        _mockEstablishmentService = new();
        _mockKs5PerformanceRepository = new();

        _service = new Level3QualificationsService(
            _mockEstablishmentService.Object,
            _mockKs5PerformanceRepository.Object);
    }

    [Theory]
    [InlineData(Level3.ALevel)]
    [InlineData(Level3.Academic)]
    [InlineData(Level3.AppliedGeneral)]
    [InlineData(Level3.TechLevel)]
    [InlineData(Level3.TLevel)]
    public async Task GetLevel3QualificationDetailsAsync_ShouldReturnEmptyModel_WhenNotFound(Level3 qualificationLevel)
    {
        // Arrange
        _mockEstablishmentService
            .Setup(r => r.GetEstablishmentMinimumAsync(fakeEstablishment.URN, It.IsAny<CancellationToken>()))
            .ReturnsAsync(fakeEstablishment);

        _mockKs5PerformanceRepository
            .Setup(r => r.GetEstablishmentPerformanceAsync(fakeEstablishment.URN, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KS5EstablishmentPerformance());

        _mockKs5PerformanceRepository
            .Setup(r => r.GetEnglandPerformanceAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KS5EnglandPerformance());

        _mockKs5PerformanceRepository
            .Setup(r => r.GetLaPerformanceAsync(fakeEstablishment.LAId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new KS5LAPerformance());

        // Act
        var result = await _service.GetLevel3QualificationDetailsAsync(fakeEstablishment.URN, qualificationLevel, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(fakeEstablishment.URN, result.Urn);
        Assert.Equal(fakeEstablishment.EstablishmentName, result.SchoolName);

        Assert.Null(result.TotalNoOfStudentCompletedQualification.Value);
        Assert.Null(result.ProgressScore.Score.Value);
        Assert.Null(result.ProgressScore.BandingRating.Value);
        Assert.Null(result.ProgressScore.ProgressSignificance.CurrentYear.Value);
        Assert.Null(result.ProgressScore.ProgressSignificance.PreviousYear!.Value);
        Assert.Null(result.ProgressScore.ProgressSignificance.TwoYearsAgo!.Value);
        Assert.Null(result.ProgressScore.ConfidenceLevelUpper.Value);
        Assert.Null(result.ProgressScore.ConfidenceLevelLower.Value);
        Assert.Null(result.ProgressScore.EnglandAverageScore.Value);
        Assert.All(result.ProgressScore.ProgressBandingPercentages, item => Assert.Null(item.Value));

        Assert.Null(result.AverageResult.NumberOfStudents.CurrentYear.Value);
        Assert.Null(result.AverageResult.NumberOfStudents.PreviousYear!.Value);
        Assert.Null(result.AverageResult.NumberOfStudents.TwoYearsAgo!.Value);

        Assert.Null(result.AverageResult.Establishment.CurrentYear.Grade.Value);
        Assert.Null(result.AverageResult.Establishment.PreviousYear!.Grade.Value);
        Assert.Null(result.AverageResult.Establishment.TwoYearsAgo!.Grade.Value);

        Assert.Null(result.AverageResult.Establishment.CurrentYear.Points.Value);
        Assert.Null(result.AverageResult.Establishment.PreviousYear!.Points.Value);
        Assert.Null(result.AverageResult.Establishment.TwoYearsAgo!.Points.Value);

        Assert.Null(result.AverageResult.LocalAuthority.CurrentYear.Grade.Value);
        Assert.Null(result.AverageResult.LocalAuthority.PreviousYear!.Grade.Value);
        Assert.Null(result.AverageResult.LocalAuthority.TwoYearsAgo!.Grade.Value);

        Assert.Null(result.AverageResult.LocalAuthority.CurrentYear.Points.Value);
        Assert.Null(result.AverageResult.LocalAuthority.PreviousYear!.Points.Value);
        Assert.Null(result.AverageResult.LocalAuthority.TwoYearsAgo!.Points.Value);

        Assert.Null(result.AverageResult.England.CurrentYear.Grade.Value);
        Assert.Null(result.AverageResult.England.PreviousYear!.Grade.Value);
        Assert.Null(result.AverageResult.England.TwoYearsAgo!.Grade.Value);

        Assert.Null(result.AverageResult.England.CurrentYear.Points.Value);
        Assert.Null(result.AverageResult.England.PreviousYear!.Points.Value);
        Assert.Null(result.AverageResult.England.TwoYearsAgo!.Points.Value);

        Assert.Null(result.AdditionalData?.TotalNoOfStudentsIncludedInThisMeasure.Value);
        Assert.Null(result.AdditionalData?.Establishment.Grade.Value);
        Assert.Null(result.AdditionalData?.Establishment.Points.Value);
        Assert.Null(result.AdditionalData?.LocalAuthority.Grade.Value);
        Assert.Null(result.AdditionalData?.LocalAuthority.Points.Value);
        Assert.Null(result.AdditionalData?.England.Grade.Value);
        Assert.Null(result.AdditionalData?.England.Points.Value);

        Assert.Null(result.AdvancedLevelMathsQualificationData?.SchoolOrCollege.Value);
        Assert.Null(result.AdvancedLevelMathsQualificationData?.LocalAuthority.Value);
        Assert.Null(result.AdvancedLevelMathsQualificationData?.England.Value);

        Assert.Null(result.DisadvantagedStudentsData.Establishment!.NumberOfStudents.Value);
        Assert.Null(result.DisadvantagedStudentsData.Establishment!.ProgressScore.Value);
        Assert.Null(result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelUpper.Value);
        Assert.Null(result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelLower.Value);
        Assert.Null(result.DisadvantagedStudentsData.Establishment!.Result.Grade.Value);
        Assert.Null(result.DisadvantagedStudentsData.Establishment!.Result.Points.Value);

        Assert.Null(result.DisadvantagedStudentsData.LocalAuthority.NumberOfStudents.Value);
        Assert.Null(result.DisadvantagedStudentsData.LocalAuthority.ProgressScore.Value);
        Assert.Null(result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper.Value);
        Assert.Null(result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower.Value);
        Assert.Null(result.DisadvantagedStudentsData.LocalAuthority.Result.Grade.Value);
        Assert.Null(result.DisadvantagedStudentsData.LocalAuthority.Result.Points.Value);

        Assert.Null(result.DisadvantagedStudentsData.England.NumberOfStudents.Value);
        Assert.Null(result.DisadvantagedStudentsData.England.ProgressScore.Value);
        Assert.Null(result.DisadvantagedStudentsData.England.ConfidenceLevelUpper.Value);
        Assert.Null(result.DisadvantagedStudentsData.England.ConfidenceLevelLower.Value);
        Assert.Null(result.DisadvantagedStudentsData.England.Result.Grade.Value);
        Assert.Null(result.DisadvantagedStudentsData.England.Result.Points.Value);

        Assert.Null(result.NonDisadvantagedStudentsData.Establishment);

        Assert.Null(result.NonDisadvantagedStudentsData.LocalAuthority.NumberOfStudents.Value);
        Assert.Null(result.NonDisadvantagedStudentsData.LocalAuthority.ProgressScore.Value);
        Assert.Null(result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper.Value);
        Assert.Null(result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower.Value);
        Assert.Null(result.NonDisadvantagedStudentsData.LocalAuthority.Result.Grade.Value);
        Assert.Null(result.NonDisadvantagedStudentsData.LocalAuthority.Result.Points.Value);

        Assert.Null(result.NonDisadvantagedStudentsData.England.NumberOfStudents.Value);
        Assert.Null(result.NonDisadvantagedStudentsData.England.ProgressScore.Value);
        Assert.Null(result.NonDisadvantagedStudentsData.England.ConfidenceLevelUpper.Value);
        Assert.Null(result.NonDisadvantagedStudentsData.England.ConfidenceLevelLower.Value);
        Assert.Null(result.NonDisadvantagedStudentsData.England.Result.Grade.Value);
        Assert.Null(result.NonDisadvantagedStudentsData.England.Result.Points.Value);

        Assert.Null(result.RetainedAndAssessedData.NumberOfStudents.CurrentYear.Value);
        Assert.Null(result.RetainedAndAssessedData.EstablishmentAll.CurrentYear.Value);
        Assert.Null(result.RetainedAndAssessedData.EstablishmentAll.PreviousYear.Value);
        Assert.Null(result.RetainedAndAssessedData.EstablishmentAll.TwoYearsAgo.Value);

        Assert.Null(result.RetainedAndAssessedData.LocalAuthorityAll.CurrentYear.Value);
        Assert.Null(result.RetainedAndAssessedData.LocalAuthorityAll.PreviousYear.Value);
        Assert.Null(result.RetainedAndAssessedData.LocalAuthorityAll.TwoYearsAgo.Value);

        Assert.Null(result.RetainedAndAssessedData.EnglandAll.CurrentYear.Value);
        Assert.Null(result.RetainedAndAssessedData.EnglandAll.PreviousYear.Value);
        Assert.Null(result.RetainedAndAssessedData.EnglandAll.TwoYearsAgo.Value);
    }

    [Theory]
    [InlineData(Level3.ALevel)]
    [InlineData(Level3.Academic)]
    [InlineData(Level3.AppliedGeneral)]
    [InlineData(Level3.TechLevel)]
    [InlineData(Level3.TLevel)]
    public async Task GetLevel3QualificationDetailsAsync_ShouldReturnData(Level3 qualificationLevel)
    {
        // Arrange
        var isAlevelQual = qualificationLevel == Level3.ALevel;
        var isAcademicQual = qualificationLevel == Level3.Academic;

        SetupData(isAlevelQual, isAcademicQual);

        // Act
        var result = await _service.GetLevel3QualificationDetailsAsync(fakeEstablishment.URN, qualificationLevel, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(fakeEstablishment.URN, result.Urn);
        Assert.Equal(fakeEstablishment.EstablishmentName, result.SchoolName);

        var expectedProgressSignificance = qualificationLevel switch
        {
            Level3.ALevel => new RelativeYearValues<CodedString>
            {
                CurrentYear = _establishmentPerformance.PROGRESS_SIGNIFICANCE_ALEV_Est_Current,
                PreviousYear = _establishmentPerformance.PROGRESS_SIGNIFICANCE_ALEV_Est_Previous,
                TwoYearsAgo = _establishmentPerformance.PROGRESS_SIGNIFICANCE_ALEV_Est_Previous2,
            },
            Level3.Academic => new RelativeYearValues<CodedString>
            {
                CurrentYear = _establishmentPerformance.PROGRESS_SIGNIFICANCE_ACAD_Est_Current,
                PreviousYear = _establishmentPerformance.PROGRESS_SIGNIFICANCE_ACAD_Est_Previous,
                TwoYearsAgo = _establishmentPerformance.PROGRESS_SIGNIFICANCE_ACAD_Est_Previous2,
            },
            Level3.AppliedGeneral => new RelativeYearValues<CodedString>
            {
                CurrentYear = _establishmentPerformance.PROGRESS_SIGNIFICANCE_AGEN_Est_Current,
                PreviousYear = _establishmentPerformance.PROGRESS_SIGNIFICANCE_AGEN_Est_Previous,
                TwoYearsAgo = _establishmentPerformance.PROGRESS_SIGNIFICANCE_AGEN_Est_Previous2,
            },
            Level3.TechLevel => new RelativeYearValues<CodedString>
            {
                CurrentYear = _establishmentPerformance.PROGRESS_SIGNIFICANCE_TECHLEV_Est_Current,
                PreviousYear = _establishmentPerformance.PROGRESS_SIGNIFICANCE_TECHLEV_Est_Previous,
                TwoYearsAgo = _establishmentPerformance.PROGRESS_SIGNIFICANCE_TECHLEV_Est_Previous2,
            },
            Level3.TLevel => new RelativeYearValues<CodedString>
            {
                CurrentYear = _establishmentPerformance.PROGRESS_SIGNIFICANCE_TLEV_Est_Current,
                PreviousYear = _establishmentPerformance.PROGRESS_SIGNIFICANCE_TLEV_Est_Previous,
                TwoYearsAgo = _establishmentPerformance.PROGRESS_SIGNIFICANCE_TLEV_Est_Previous2,
            },
            _ => throw new ArgumentOutOfRangeException(nameof(qualificationLevel), qualificationLevel, null),
        };
        Assert.Equal(expectedProgressSignificance.CurrentYear, result.ProgressScore.ProgressSignificance.CurrentYear);
        Assert.Equal(expectedProgressSignificance.PreviousYear, result.ProgressScore.ProgressSignificance.PreviousYear);
        Assert.Equal(expectedProgressSignificance.TwoYearsAgo, result.ProgressScore.ProgressSignificance.TwoYearsAgo);

        if (qualificationLevel == Level3.ALevel)
        {
            Assert.Equal(_establishmentPerformance.TALLPUP_ALEV_1618_Est_Current_Num_Coded, result.TotalNoOfStudentCompletedQualification);
            Assert.Equal(_establishmentPerformance.VA_INS_ALEV_Est_Current_Num_Coded, result.ProgressScore.Score);
            Assert.Equal(_establishmentPerformance.PROGRESS_BAND_ALEV_Est_Current, result.ProgressScore.BandingRating);
            Assert.Equal(_establishmentPerformance.UCI_INS_ALEV_Est_Current_Num_Coded, result.ProgressScore.ConfidenceLevelUpper);
            Assert.Equal(_establishmentPerformance.LCI_INS_ALEV_Est_Current_Num_Coded, result.ProgressScore.ConfidenceLevelLower);

            Assert.Equal(_establishmentPerformance.TALLPUP_ALEV_1618_Est_Current_Num_Coded, result.AverageResult.NumberOfStudents.CurrentYear);
            Assert.Equal(_establishmentPerformance.TALLPUP_ALEV_1618_Est_Previous_Num_Coded, result.AverageResult.NumberOfStudents.PreviousYear);
            Assert.Equal(_establishmentPerformance.TALLPUP_ALEV_1618_Est_Previous2_Num_Coded, result.AverageResult.NumberOfStudents.TwoYearsAgo);

            Assert.Equal(_establishmentPerformance.TALLPPE_ALEV_1618_Est_Current_Num_Coded, result.AverageResult.Establishment.CurrentYear.Points);
            Assert.Equal(_establishmentPerformance.TALLPPE_ALEV_1618_Est_Previous_Num_Coded, result.AverageResult.Establishment.PreviousYear!.Points);
            Assert.Equal(_establishmentPerformance.TALLPPE_ALEV_1618_Est_Previous2_Num_Coded, result.AverageResult.Establishment.TwoYearsAgo!.Points);

            Assert.Equal(_establishmentPerformance.TALLPPEGRD_ALEV_1618_Est_Current, result.AverageResult.Establishment.CurrentYear.Grade);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_ALEV_1618_Est_Previous, result.AverageResult.Establishment.PreviousYear!.Grade);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_ALEV_1618_Est_Previous2, result.AverageResult.Establishment.TwoYearsAgo!.Grade);

            // Establishment Additional data
            Assert.Equal(_establishmentPerformance.TINCLUDE_B3_Est_Current_Num_Coded, result.AdditionalData!.TotalNoOfStudentsIncludedInThisMeasure);
            Assert.Equal(_establishmentPerformance.TB3PTSE_Est_Current_Num_Coded, result.AdditionalData.Establishment.Points);
            Assert.Equal(_establishmentPerformance.TB3PTSE_GRD_Est_Current, result.AdditionalData.Establishment.Grade);

            Assert.Equal(_englandPerformance.VA_INS_ALEV_Eng_Current_Num_Coded, result.ProgressScore.EnglandAverageScore);
            Assert.Equal(new CodedDouble[] { _englandPerformance.ProgBand_Alev_Band1_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Alev_Band2_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Alev_Band3_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Alev_Band4_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Alev_Band5_Eng_Current_Pct_Coded }, result.ProgressScore.ProgressBandingPercentages);


            // England Average result data
            Assert.Equal(_englandPerformance.TALLPPE_ALEV_1618_Eng_Current_Num_Coded, result.AverageResult.England.CurrentYear.Points);
            Assert.Equal(_englandPerformance.TALLPPE_ALEV_1618_Eng_Previous_Num_Coded, result.AverageResult.England.PreviousYear!.Points);
            Assert.Equal(_englandPerformance.TALLPPE_ALEV_1618_Eng_Previous2_Num_Coded, result.AverageResult.England.TwoYearsAgo!.Points);

            Assert.Equal(_englandPerformance.TALLPPEGRD_ALEV_1618_Eng_Current, result.AverageResult.England.CurrentYear.Grade);
            Assert.Equal(_englandPerformance.TALLPPEGRD_ALEV_1618_Eng_Previous, result.AverageResult.England.PreviousYear!.Grade);
            Assert.Equal(_englandPerformance.TALLPPEGRD_ALEV_1618_Eng_Previous2, result.AverageResult.England.TwoYearsAgo!.Grade);
                        
            Assert.Equal(_englandPerformance.TB3PTSE_Eng_Current_Num_Coded, result.AdditionalData.England.Points);
            Assert.Equal(_englandPerformance.TB3PTSE_GRD_Eng_Current, result.AdditionalData.England.Grade);

            // LA Additional data
            Assert.Equal(_laPerformance.TALLPPE_ALEV_1618_LA_Current_Num_Coded, result.AverageResult.LocalAuthority.CurrentYear.Points);
            Assert.Equal(_laPerformance.TALLPPE_ALEV_1618_LA_Previous_Num_Coded, result.AverageResult.LocalAuthority.PreviousYear!.Points);
            Assert.Equal(_laPerformance.TALLPPE_ALEV_1618_LA_Previous2_Num_Coded, result.AverageResult.LocalAuthority.TwoYearsAgo!.Points);

            // LA Average result data
            Assert.Equal(_laPerformance.TALLPPEGRD_ALEV_1618_LA_Current, result.AverageResult.LocalAuthority.CurrentYear.Grade);
            Assert.Equal(_laPerformance.TALLPPEGRD_ALEV_1618_LA_Previous, result.AverageResult.LocalAuthority.PreviousYear!.Grade);
            Assert.Equal(_laPerformance.TALLPPEGRD_ALEV_1618_LA_Previous2, result.AverageResult.LocalAuthority.TwoYearsAgo!.Grade);
                        
            Assert.Equal(_laPerformance.TB3PTSE_LA_Current_Num_Coded, result.AdditionalData.LocalAuthority.Points);
            Assert.Equal(_laPerformance.TB3PTSE_GRD_LA_Current, result.AdditionalData.LocalAuthority.Grade);

            // AdvancedLevelMathsQualificationData
            Assert.Null(result.AdvancedLevelMathsQualificationData?.SchoolOrCollege);
            Assert.Null(result.AdvancedLevelMathsQualificationData?.LocalAuthority);
            Assert.Null(result.AdvancedLevelMathsQualificationData?.England);

            // Disadvantaged students - Establishment - A Levels
            Assert.Equal(_establishmentPerformance.TALLPUP_ALEV_1618_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.NumberOfStudents);
            Assert.Equal(_establishmentPerformance.VA_INS_ALEV_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ProgressScore);
            Assert.Equal(_establishmentPerformance.UCI_INS_ALEV_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelUpper);
            Assert.Equal(_establishmentPerformance.LCI_INS_ALEV_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelLower);
            Assert.Equal(_establishmentPerformance.TALLPPE_ALEV_1618_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.Result.Points);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_ALEV_DIS_Est_Current, result.DisadvantagedStudentsData.Establishment!.Result.Grade);

            // Disadvantaged students - LocalAuthority  - A Levels
            Assert.Equal(_laPerformance.TALLPUP_ALEV_1618_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(_laPerformance.VA_INS_ALEV_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ProgressScore);
            Assert.Equal(_laPerformance.UCI_INS_ALEV_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper);
            Assert.Equal(_laPerformance.LCI_INS_ALEV_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower);
            Assert.Equal(_laPerformance.TALLPPE_ALEV_1618_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.Result.Points);
            Assert.Equal(_laPerformance.TALLPPEGRD_ALEV_DIS_LA_Current, result.DisadvantagedStudentsData.LocalAuthority.Result.Grade);

            // Disadvantaged students - England  - A Levels
            Assert.Equal(_englandPerformance.TALLPUP_ALEV_1618_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(_englandPerformance.VA_INS_ALEV_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ProgressScore);
            Assert.Equal(_englandPerformance.UCI_INS_ALEV_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ConfidenceLevelUpper);
            Assert.Equal(_englandPerformance.LCI_INS_ALEV_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ConfidenceLevelLower);
            Assert.Equal(_englandPerformance.TALLPPE_ALEV_1618_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(_englandPerformance.TALLPPEGRD_ALEV_DIS_Eng_Current, result.DisadvantagedStudentsData.England.Result.Grade);

            // NonDisadvantaged students - LocalAuthority - A Levels
            Assert.Equal(_laPerformance.TALLPUP_ALEV_1618_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(_laPerformance.VA_INS_ALEV_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ProgressScore);
            Assert.Equal(_laPerformance.UCI_INS_ALEV_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper);
            Assert.Equal(_laPerformance.LCI_INS_ALEV_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower);
            Assert.Equal(_laPerformance.TALLPPE_ALEV_1618_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.Result.Points);
            Assert.Equal(_laPerformance.TALLPPEGRD_ALEV_NOTDIS_LA_Current, result.NonDisadvantagedStudentsData.LocalAuthority.Result.Grade);

            // NonDisadvantaged students - England - A Levels
            Assert.Equal(_englandPerformance.TALLPUP_ALEV_1618_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(_englandPerformance.VA_INS_ALEV_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ProgressScore);
            Assert.Equal(_englandPerformance.UCI_INS_ALEV_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ConfidenceLevelUpper);
            Assert.Equal(_englandPerformance.LCI_INS_ALEV_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ConfidenceLevelLower);
            Assert.Equal(_englandPerformance.TALLPPE_ALEV_1618_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(_englandPerformance.TALLPPEGRD_ALEV_NOTDIS_Eng_Current, result.NonDisadvantagedStudentsData.England.Result.Grade);

            // Retention measures - A Levels
            Assert.Equal(_establishmentPerformance.T_INSCOPE_ALEV_RET_Est_Current_Num_Coded, result.RetainedAndAssessedData.NumberOfStudents.CurrentYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_ALEV_Est_Current_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.CurrentYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_ALEV_Est_Previous_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.PreviousYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_ALEV_Est_Previous2_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.TwoYearsAgo);

            Assert.Equal(_laPerformance.PT_RET_ASSESSED_ALEV_LA_Current_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.CurrentYear);
            Assert.Equal(_laPerformance.PT_RET_ASSESSED_ALEV_LA_Previous_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.PreviousYear);
            Assert.Equal(_laPerformance.PT_RET_ASSESSED_ALEV_LA_Previous2_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.TwoYearsAgo);

            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_ALEV_Eng_Current_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.CurrentYear);
            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_ALEV_Eng_Previous_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.PreviousYear);
            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_ALEV_Eng_Previous2_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.TwoYearsAgo);
        }
        else if (qualificationLevel == Level3.Academic)
        {
            Assert.Equal(_establishmentPerformance.TALLPUP_ACAD_1618_Est_Current_Num_Coded, result.TotalNoOfStudentCompletedQualification);
            Assert.Equal(_establishmentPerformance.VA_INS_ACAD_Est_Current_Num_Coded, result.ProgressScore.Score);
            Assert.Equal(_establishmentPerformance.PROGRESS_BAND_ACAD_Est_Current, result.ProgressScore.BandingRating);
            Assert.Equal(_establishmentPerformance.UCI_INS_ACAD_Est_Current_Num_Coded, result.ProgressScore.ConfidenceLevelUpper);
            Assert.Equal(_establishmentPerformance.LCI_INS_ACAD_Est_Current_Num_Coded, result.ProgressScore.ConfidenceLevelLower);

            Assert.Equal(_establishmentPerformance.TALLPUP_ACAD_1618_Est_Current_Num_Coded, result.AverageResult.NumberOfStudents.CurrentYear);
            Assert.Equal(_establishmentPerformance.TALLPUP_ACAD_1618_Est_Previous_Num_Coded, result.AverageResult.NumberOfStudents.PreviousYear);
            Assert.Equal(_establishmentPerformance.TALLPUP_ACAD_1618_Est_Previous2_Num_Coded, result.AverageResult.NumberOfStudents.TwoYearsAgo);

            Assert.Equal(_establishmentPerformance.TALLPPE_ACAD_1618_Est_Current_Num_Coded, result.AverageResult.Establishment.CurrentYear.Points);
            Assert.Equal(_establishmentPerformance.TALLPPE_ACAD_1618_Est_Previous_Num_Coded, result.AverageResult.Establishment.PreviousYear!.Points);
            Assert.Equal(_establishmentPerformance.TALLPPE_ACAD_1618_Est_Previous2_Num_Coded, result.AverageResult.Establishment.TwoYearsAgo!.Points);

            Assert.Equal(_establishmentPerformance.TALLPPEGRD_ACAD_1618_Est_Current, result.AverageResult.Establishment.CurrentYear.Grade);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_ACAD_1618_Est_Previous, result.AverageResult.Establishment.PreviousYear!.Grade);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_ACAD_1618_Est_Previous2, result.AverageResult.Establishment.TwoYearsAgo!.Grade);

            // Establishment Additional data
            Assert.Null(result.AdditionalData?.TotalNoOfStudentsIncludedInThisMeasure);
            Assert.Null(result.AdditionalData?.Establishment.Points);
            Assert.Null(result.AdditionalData?.Establishment.Grade);

            // England Average result data
            Assert.Equal(_englandPerformance.VA_INS_ACAD_Eng_Current_Num_Coded, result.ProgressScore.EnglandAverageScore);
            Assert.Equal(new CodedDouble[] { _englandPerformance.ProgBand_Acad_Band1_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Acad_Band2_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Acad_Band3_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Acad_Band4_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Acad_Band5_Eng_Current_Pct_Coded }, result.ProgressScore.ProgressBandingPercentages);

            Assert.Equal(_englandPerformance.TALLPPE_ACAD_1618_Eng_Current_Num_Coded, result.AverageResult.England.CurrentYear.Points);
            Assert.Equal(_englandPerformance.TALLPPE_ACAD_1618_Eng_Previous_Num_Coded, result.AverageResult.England.PreviousYear!.Points);
            Assert.Equal(_englandPerformance.TALLPPE_ACAD_1618_Eng_Previous2_Num_Coded, result.AverageResult.England.TwoYearsAgo!.Points);

            Assert.Equal(_englandPerformance.TALLPPEGRD_ACAD_1618_Eng_Current, result.AverageResult.England.CurrentYear.Grade);
            Assert.Equal(_englandPerformance.TALLPPEGRD_ACAD_1618_Eng_Previous, result.AverageResult.England.PreviousYear!.Grade);
            Assert.Equal(_englandPerformance.TALLPPEGRD_ACAD_1618_Eng_Previous2, result.AverageResult.England.TwoYearsAgo!.Grade);

            // England Additional data
            Assert.Null(result.AdditionalData?.England.Points);
            Assert.Null(result.AdditionalData?.England.Grade);

            // LA Average result data
            Assert.Equal(_laPerformance.TALLPPE_ACAD_1618_LA_Current_Num_Coded, result.AverageResult.LocalAuthority.CurrentYear.Points);
            Assert.Equal(_laPerformance.TALLPPE_ACAD_1618_LA_Previous_Num_Coded, result.AverageResult.LocalAuthority.PreviousYear!.Points);
            Assert.Equal(_laPerformance.TALLPPE_ACAD_1618_LA_Previous2_Num_Coded, result.AverageResult.LocalAuthority.TwoYearsAgo!.Points);

            Assert.Equal(_laPerformance.TALLPPEGRD_ACAD_1618_LA_Current, result.AverageResult.LocalAuthority.CurrentYear.Grade);
            Assert.Equal(_laPerformance.TALLPPEGRD_ACAD_1618_LA_Previous, result.AverageResult.LocalAuthority.PreviousYear!.Grade);
            Assert.Equal(_laPerformance.TALLPPEGRD_ACAD_1618_LA_Previous2, result.AverageResult.LocalAuthority.TwoYearsAgo!.Grade);

            // LA Additional data
            Assert.Null(result.AdditionalData?.LocalAuthority.Points);
            Assert.Null(result.AdditionalData?.LocalAuthority.Grade);

            // AdvancedLevelMathsQualificationData
            Assert.Equal(_establishmentPerformance.L3M_PER_Est_Current_Pct_Coded, result.AdvancedLevelMathsQualificationData?.SchoolOrCollege);
            Assert.Equal(_laPerformance.L3M_PER_LA_Current_Pct_Coded, result.AdvancedLevelMathsQualificationData?.LocalAuthority);
            Assert.Equal(_englandPerformance.L3M_PER_Eng_Current_Pct_Coded, result.AdvancedLevelMathsQualificationData?.England);

            // Disadvantaged students - Establishment - Academic Qualifications
            Assert.Equal(_establishmentPerformance.TALLPUP_ACAD_1618_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.NumberOfStudents);
            Assert.Equal(_establishmentPerformance.VA_INS_ACAD_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ProgressScore);
            Assert.Equal(_establishmentPerformance.UCI_INS_ACAD_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelUpper);
            Assert.Equal(_establishmentPerformance.LCI_INS_ACAD_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelLower);
            Assert.Equal(_establishmentPerformance.TALLPPE_ACAD_1618_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.Result.Points);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_ACAD_DIS_Est_Current, result.DisadvantagedStudentsData.Establishment!.Result.Grade);

            // Disadvantaged students - LocalAuthority - Academic Qualifications
            Assert.Equal(_laPerformance.TALLPUP_ACAD_1618_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(_laPerformance.VA_INS_ACAD_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ProgressScore);
            Assert.Equal(_laPerformance.UCI_INS_ACAD_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper);
            Assert.Equal(_laPerformance.LCI_INS_ACAD_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower);
            Assert.Equal(_laPerformance.TALLPPE_ACAD_1618_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.Result.Points);
            Assert.Equal(_laPerformance.TALLPPEGRD_ACAD_DIS_LA_Current, result.DisadvantagedStudentsData.LocalAuthority.Result.Grade);

            // Disadvantaged students - England - Academic Qualifications
            Assert.Equal(_englandPerformance.TALLPUP_ACAD_1618_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(_englandPerformance.VA_INS_ACAD_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ProgressScore);
            Assert.Equal(_englandPerformance.UCI_INS_ACAD_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ConfidenceLevelUpper);
            Assert.Equal(_englandPerformance.LCI_INS_ACAD_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ConfidenceLevelLower);
            Assert.Equal(_englandPerformance.TALLPPE_ACAD_1618_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(_englandPerformance.TALLPPEGRD_ACAD_DIS_Eng_Current, result.DisadvantagedStudentsData.England.Result.Grade);

            // NonDisadvantaged students - LocalAuthority - Academic Qualifications
            Assert.Equal(_laPerformance.TALLPUP_ACAD_1618_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(_laPerformance.VA_INS_ACAD_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ProgressScore);
            Assert.Equal(_laPerformance.UCI_INS_ACAD_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper);
            Assert.Equal(_laPerformance.LCI_INS_ACAD_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower);
            Assert.Equal(_laPerformance.TALLPPE_ACAD_1618_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.Result.Points);
            Assert.Equal(_laPerformance.TALLPPEGRD_ACAD_NOTDIS_LA_Current, result.NonDisadvantagedStudentsData.LocalAuthority.Result.Grade);

            // NonDisadvantaged students - England - Academic Qualifications
            Assert.Equal(_englandPerformance.TALLPUP_ACAD_1618_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(_englandPerformance.VA_INS_ACAD_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ProgressScore);
            Assert.Equal(_englandPerformance.UCI_INS_ACAD_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ConfidenceLevelUpper);
            Assert.Equal(_englandPerformance.LCI_INS_ACAD_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ConfidenceLevelLower);
            Assert.Equal(_englandPerformance.TALLPPE_ACAD_1618_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(_englandPerformance.TALLPPEGRD_ACAD_NOTDIS_Eng_Current, result.NonDisadvantagedStudentsData.England.Result.Grade);

            // Retention measures - Academic qualifications
            Assert.Equal(_establishmentPerformance.T_INSCOPE_ACAD_RET_Est_Current_Num_Coded, result.RetainedAndAssessedData.NumberOfStudents.CurrentYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_ACAD_Est_Current_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.CurrentYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_ACAD_Est_Previous_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.PreviousYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_ACAD_Est_Previous2_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.TwoYearsAgo);

            Assert.Equal(_laPerformance.PT_RET_ASSESSED_ACAD_LA_Current_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.CurrentYear);
            Assert.Equal(_laPerformance.PT_RET_ASSESSED_ACAD_LA_Previous_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.PreviousYear);
            Assert.Equal(_laPerformance.PT_RET_ASSESSED_ACAD_LA_Previous2_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.TwoYearsAgo);

            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_ACAD_Eng_Current_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.CurrentYear);
            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_ACAD_Eng_Previous_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.PreviousYear);
            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_ACAD_Eng_Previous2_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.TwoYearsAgo);
        }
        else if (qualificationLevel == Level3.AppliedGeneral)
        {
            Assert.Equal(_establishmentPerformance.TALLPUP_AGEN_Est_Current_Num_Coded, result.TotalNoOfStudentCompletedQualification);
            Assert.Equal(_establishmentPerformance.VA_INS_AGEN_Est_Current_Num_Coded, result.ProgressScore.Score);
            Assert.Equal(_establishmentPerformance.PROGRESS_BAND_AGEN_Est_Current, result.ProgressScore.BandingRating);
            Assert.Equal(_establishmentPerformance.UCI_INS_AGEN_Est_Current_Num_Coded, result.ProgressScore.ConfidenceLevelUpper);
            Assert.Equal(_establishmentPerformance.LCI_INS_AGEN_Est_Current_Num_Coded, result.ProgressScore.ConfidenceLevelLower);

            Assert.Equal(_establishmentPerformance.TALLPUP_AGEN_Est_Current_Num_Coded, result.AverageResult.NumberOfStudents.CurrentYear);
            Assert.Equal(_establishmentPerformance.TALLPUP_AGEN_Est_Previous_Num_Coded, result.AverageResult.NumberOfStudents.PreviousYear);
            Assert.Equal(_establishmentPerformance.TALLPUP_AGEN_Est_Previous2_Num_Coded, result.AverageResult.NumberOfStudents.TwoYearsAgo);

            Assert.Equal(_establishmentPerformance.TALLPPE_AGEN_Est_Current_Num_Coded, result.AverageResult.Establishment.CurrentYear.Points);
            Assert.Equal(_establishmentPerformance.TALLPPE_AGEN_Est_Previous_Num_Coded, result.AverageResult.Establishment.PreviousYear!.Points);
            Assert.Equal(_establishmentPerformance.TALLPPE_AGEN_Est_Previous2_Num_Coded, result.AverageResult.Establishment.TwoYearsAgo!.Points);

            Assert.Equal(_establishmentPerformance.TALLPPEGRD_AGEN_Est_Current, result.AverageResult.Establishment.CurrentYear.Grade);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_AGEN_Est_Previous, result.AverageResult.Establishment.PreviousYear!.Grade);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_AGEN_Est_Previous2, result.AverageResult.Establishment.TwoYearsAgo!.Grade);

            // Establishment Additional data
            Assert.Null(result.AdditionalData?.TotalNoOfStudentsIncludedInThisMeasure);
            Assert.Null(result.AdditionalData?.Establishment.Points);
            Assert.Null(result.AdditionalData?.Establishment.Grade);

            // England Average result data
            Assert.Equal(_englandPerformance.VA_INS_AGEN_Eng_Current_Num_Coded, result.ProgressScore.EnglandAverageScore);
            Assert.Equal(new CodedDouble[] { _englandPerformance.ProgBand_Agen_Band1_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Agen_Band2_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Agen_Band3_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Agen_Band4_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_Agen_Band5_Eng_Current_Pct_Coded }, result.ProgressScore.ProgressBandingPercentages);

            Assert.Equal(_englandPerformance.TALLPPE_AGEN_Eng_Current_Num_Coded, result.AverageResult.England.CurrentYear.Points);
            Assert.Equal(_englandPerformance.TALLPPE_AGEN_Eng_Previous_Num_Coded, result.AverageResult.England.PreviousYear!.Points);
            Assert.Equal(_englandPerformance.TALLPPE_AGEN_Eng_Previous2_Num_Coded, result.AverageResult.England.TwoYearsAgo!.Points);

            Assert.Equal(_englandPerformance.TALLPPEGRD_AGEN_Eng_Current, result.AverageResult.England.CurrentYear.Grade);
            Assert.Equal(_englandPerformance.TALLPPEGRD_AGEN_Eng_Previous, result.AverageResult.England.PreviousYear!.Grade);
            Assert.Equal(_englandPerformance.TALLPPEGRD_AGEN_Eng_Previous2, result.AverageResult.England.TwoYearsAgo!.Grade);

            // England Additional data
            Assert.Null(result.AdditionalData?.England.Points);
            Assert.Null(result.AdditionalData?.England.Grade);

            // LA Average result data
            Assert.Equal(_laPerformance.TALLPPE_AGEN_LA_Current_Num_Coded, result.AverageResult.LocalAuthority.CurrentYear.Points);
            Assert.Equal(_laPerformance.TALLPPE_AGEN_LA_Previous_Num_Coded, result.AverageResult.LocalAuthority.PreviousYear!.Points);
            Assert.Equal(_laPerformance.TALLPPE_AGEN_LA_Previous2_Num_Coded, result.AverageResult.LocalAuthority.TwoYearsAgo!.Points);

            Assert.Equal(_laPerformance.TALLPPEGRD_AGEN_LA_Current, result.AverageResult.LocalAuthority.CurrentYear.Grade);
            Assert.Equal(_laPerformance.TALLPPEGRD_AGEN_LA_Previous, result.AverageResult.LocalAuthority.PreviousYear!.Grade);
            Assert.Equal(_laPerformance.TALLPPEGRD_AGEN_LA_Previous2, result.AverageResult.LocalAuthority.TwoYearsAgo!.Grade);

            // LA Additional data
            Assert.Null(result.AdditionalData?.LocalAuthority.Points);
            Assert.Null(result.AdditionalData?.LocalAuthority.Grade);

            // AdvancedLevelMathsQualificationData
            Assert.Null(result.AdvancedLevelMathsQualificationData?.SchoolOrCollege);
            Assert.Null(result.AdvancedLevelMathsQualificationData?.LocalAuthority);
            Assert.Null(result.AdvancedLevelMathsQualificationData?.England);

            // Disadvantaged students - Establishment
            Assert.Equal(_establishmentPerformance.TALLPUP_AGEN_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.NumberOfStudents);
            Assert.Equal(_establishmentPerformance.VA_INS_AGEN_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ProgressScore);
            Assert.Equal(_establishmentPerformance.UCI_INS_AGEN_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelUpper);
            Assert.Equal(_establishmentPerformance.LCI_INS_AGEN_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelLower);
            Assert.Equal(_establishmentPerformance.TALLPPE_AGEN_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.Result.Points);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_AGEN_DIS_Est_Current, result.DisadvantagedStudentsData.Establishment!.Result.Grade);

            // Disadvantaged students - LocalAuthority
            Assert.Equal(_laPerformance.TALLPUP_AGEN_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(_laPerformance.VA_INS_AGEN_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ProgressScore);
            Assert.Equal(_laPerformance.UCI_INS_AGEN_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper);
            Assert.Equal(_laPerformance.LCI_INS_AGEN_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower);
            Assert.Equal(_laPerformance.TALLPPE_AGEN_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.Result.Points);
            Assert.Equal(_laPerformance.TALLPPEGRD_AGEN_DIS_LA_Current, result.DisadvantagedStudentsData.LocalAuthority.Result.Grade);

            // Disadvantaged students - England
            Assert.Equal(_englandPerformance.TALLPUP_AGEN_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(_englandPerformance.VA_INS_AGEN_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ProgressScore);
            Assert.Equal(_englandPerformance.UCI_INS_AGEN_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ConfidenceLevelUpper);
            Assert.Equal(_englandPerformance.LCI_INS_AGEN_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ConfidenceLevelLower);
            Assert.Equal(_englandPerformance.TALLPPE_AGEN_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(_englandPerformance.TALLPPEGRD_AGEN_DIS_Eng_Current, result.DisadvantagedStudentsData.England.Result.Grade);

            // NonDisadvantaged students - LocalAuthority
            Assert.Equal(_laPerformance.TALLPUP_AGEN_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(_laPerformance.VA_INS_AGEN_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ProgressScore);
            Assert.Equal(_laPerformance.UCI_INS_AGEN_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper);
            Assert.Equal(_laPerformance.LCI_INS_AGEN_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower);
            Assert.Equal(_laPerformance.TALLPPE_AGEN_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.Result.Points);
            Assert.Equal(_laPerformance.TALLPPEGRD_AGEN_NOTDIS_LA_Current, result.NonDisadvantagedStudentsData.LocalAuthority.Result.Grade);

            // NonDisadvantaged students - England
            Assert.Equal(_englandPerformance.TALLPUP_AGEN_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(_englandPerformance.VA_INS_AGEN_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ProgressScore);
            Assert.Equal(_englandPerformance.UCI_INS_AGEN_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ConfidenceLevelUpper);
            Assert.Equal(_englandPerformance.LCI_INS_AGEN_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ConfidenceLevelLower);
            Assert.Equal(_englandPerformance.TALLPPE_AGEN_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(_englandPerformance.TALLPPEGRD_AGEN_NOTDIS_Eng_Current, result.NonDisadvantagedStudentsData.England.Result.Grade);

            // Retention measures
            Assert.Equal(_establishmentPerformance.T_INSCOPE_AGEN_RET_Est_Current_Num_Coded, result.RetainedAndAssessedData.NumberOfStudents.CurrentYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_AGEN_Est_Current_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.CurrentYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_AGEN_Est_Previous_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.PreviousYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_AGEN_Est_Previous2_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.TwoYearsAgo);

            Assert.Equal(_laPerformance.PT_RET_ASSESSED_AGEN_LA_Current_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.CurrentYear);
            Assert.Equal(_laPerformance.PT_RET_ASSESSED_AGEN_LA_Previous_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.PreviousYear);
            Assert.Equal(_laPerformance.PT_RET_ASSESSED_AGEN_LA_Previous2_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.TwoYearsAgo);

            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_AGEN_Eng_Current_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.CurrentYear);
            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_AGEN_Eng_Previous_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.PreviousYear);
            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_AGEN_Eng_Previous2_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.TwoYearsAgo);
        }
        else if (qualificationLevel == Level3.TechLevel)
        {
            Assert.Equal(_establishmentPerformance.TALLPUP_TECHLEV_Est_Current_Num_Coded, result.TotalNoOfStudentCompletedQualification);
            Assert.Equal(_establishmentPerformance.VA_INS_TECHLEV_Est_Current_Num_Coded, result.ProgressScore.Score);
            Assert.Equal(_establishmentPerformance.PROGRESS_BAND_TECHLEV_Est_Current, result.ProgressScore.BandingRating);
            Assert.Equal(_establishmentPerformance.UCI_INS_TECHLEV_Est_Current_Num_Coded, result.ProgressScore.ConfidenceLevelUpper);
            Assert.Equal(_establishmentPerformance.LCI_INS_TECHLEV_Est_Current_Num_Coded, result.ProgressScore.ConfidenceLevelLower);

            Assert.Equal(_establishmentPerformance.TALLPUP_TECHLEV_Est_Current_Num_Coded, result.AverageResult.NumberOfStudents.CurrentYear);
            Assert.Equal(_establishmentPerformance.TALLPUP_TECHLEV_Est_Previous_Num_Coded, result.AverageResult.NumberOfStudents.PreviousYear);
            Assert.Equal(_establishmentPerformance.TALLPUP_TECHLEV_Est_Previous2_Num_Coded, result.AverageResult.NumberOfStudents.TwoYearsAgo);

            Assert.Equal(_establishmentPerformance.TALLPPE_TECHLEV_Est_Current_Num_Coded, result.AverageResult.Establishment.CurrentYear.Points);
            Assert.Equal(_establishmentPerformance.TALLPPE_TECHLEV_Est_Previous_Num_Coded, result.AverageResult.Establishment.PreviousYear!.Points);
            Assert.Equal(_establishmentPerformance.TALLPPE_TECHLEV_Est_Previous2_Num_Coded, result.AverageResult.Establishment.TwoYearsAgo!.Points);

            Assert.Equal(_establishmentPerformance.TALLPPEGRD_TECHLEV_Est_Current, result.AverageResult.Establishment.CurrentYear.Grade);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_TECHLEV_Est_Previous, result.AverageResult.Establishment.PreviousYear!.Grade);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_TECHLEV_Est_Previous2, result.AverageResult.Establishment.TwoYearsAgo!.Grade);

            // Establishment Additional data
            Assert.Null(result.AdditionalData?.TotalNoOfStudentsIncludedInThisMeasure);
            Assert.Null(result.AdditionalData?.Establishment.Points);
            Assert.Null(result.AdditionalData?.Establishment.Grade);

            // England Average result data
            Assert.Equal(_englandPerformance.VA_INS_TECHLEV_Eng_Current_Num_Coded, result.ProgressScore.EnglandAverageScore);
            Assert.Equal(new CodedDouble[] { _englandPerformance.ProgBand_TECHLEV_Band1_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_TECHLEV_Band2_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_TECHLEV_Band3_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_TECHLEV_Band4_Eng_Current_Pct_Coded, _englandPerformance.ProgBand_TECHLEV_Band5_Eng_Current_Pct_Coded }, result.ProgressScore.ProgressBandingPercentages);

            Assert.Equal(_englandPerformance.TALLPPE_TECHLEV_Eng_Current_Num_Coded, result.AverageResult.England.CurrentYear.Points);
            Assert.Equal(_englandPerformance.TALLPPE_TECHLEV_Eng_Previous_Num_Coded, result.AverageResult.England.PreviousYear!.Points);
            Assert.Equal(_englandPerformance.TALLPPE_TECHLEV_Eng_Previous2_Num_Coded, result.AverageResult.England.TwoYearsAgo!.Points);

            Assert.Equal(_englandPerformance.TALLPPEGRD_TECHLEV_Eng_Current, result.AverageResult.England.CurrentYear.Grade);
            Assert.Equal(_englandPerformance.TALLPPEGRD_TECHLEV_Eng_Previous, result.AverageResult.England.PreviousYear!.Grade);
            Assert.Equal(_englandPerformance.TALLPPEGRD_TECHLEV_Eng_Previous2, result.AverageResult.England.TwoYearsAgo!.Grade);

            // England Additional data
            Assert.Null(result.AdditionalData?.England.Points);
            Assert.Null(result.AdditionalData?.England.Grade);

            // LA Average result data
            Assert.Equal(_laPerformance.TALLPPE_TECHLEV_LA_Current_Num_Coded, result.AverageResult.LocalAuthority.CurrentYear.Points);
            Assert.Equal(_laPerformance.TALLPPE_TECHLEV_LA_Previous_Num_Coded, result.AverageResult.LocalAuthority.PreviousYear!.Points);
            Assert.Equal(_laPerformance.TALLPPE_TECHLEV_LA_Previous2_Num_Coded, result.AverageResult.LocalAuthority.TwoYearsAgo!.Points);

            Assert.Equal(_laPerformance.TALLPPEGRD_TECHLEV_LA_Current, result.AverageResult.LocalAuthority.CurrentYear.Grade);
            Assert.Equal(_laPerformance.TALLPPEGRD_TECHLEV_LA_Previous, result.AverageResult.LocalAuthority.PreviousYear!.Grade);
            Assert.Equal(_laPerformance.TALLPPEGRD_TECHLEV_LA_Previous2, result.AverageResult.LocalAuthority.TwoYearsAgo!.Grade);

            // LA Additional data
            Assert.Null(result.AdditionalData?.LocalAuthority.Points);
            Assert.Null(result.AdditionalData?.LocalAuthority.Grade);

            // AdvancedLevelMathsQualificationData
            Assert.Null(result.AdvancedLevelMathsQualificationData?.SchoolOrCollege);
            Assert.Null(result.AdvancedLevelMathsQualificationData?.LocalAuthority);
            Assert.Null(result.AdvancedLevelMathsQualificationData?.England);

            // Disadvantaged students - Establishment
            Assert.Equal(_establishmentPerformance.TALLPUP_TECHLEV_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.NumberOfStudents);
            Assert.Equal(_establishmentPerformance.VA_INS_TECHLEV_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ProgressScore);
            Assert.Equal(_establishmentPerformance.UCI_INS_TECHLEV_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelUpper);
            Assert.Equal(_establishmentPerformance.LCI_INS_TECHLEV_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelLower);
            Assert.Equal(_establishmentPerformance.TALLPPE_TECHLEV_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.Result.Points);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_TECHLEV_DIS_Est_Current, result.DisadvantagedStudentsData.Establishment!.Result.Grade);

            // Disadvantaged students - LocalAuthority
            Assert.Equal(_laPerformance.TALLPUP_TECHLEV_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(_laPerformance.VA_INS_TECHLEV_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ProgressScore);
            Assert.Equal(_laPerformance.UCI_INS_TECHLEV_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper);
            Assert.Equal(_laPerformance.LCI_INS_TECHLEV_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower);
            Assert.Equal(_laPerformance.TALLPPE_TECHLEV_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.Result.Points);
            Assert.Equal(_laPerformance.TALLPPEGRD_TECHLEV_DIS_LA_Current, result.DisadvantagedStudentsData.LocalAuthority.Result.Grade);

            // Disadvantaged students - England
            Assert.Equal(_englandPerformance.TALLPUP_TECHLEV_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(_englandPerformance.VA_INS_TECHLEV_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ProgressScore);
            Assert.Equal(_englandPerformance.UCI_INS_TECHLEV_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ConfidenceLevelUpper);
            Assert.Equal(_englandPerformance.LCI_INS_TECHLEV_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ConfidenceLevelLower);
            Assert.Equal(_englandPerformance.TALLPPE_TECHLEV_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(_englandPerformance.TALLPPEGRD_TECHLEV_DIS_Eng_Current, result.DisadvantagedStudentsData.England.Result.Grade);

            // NonDisadvantaged students - LocalAuthority
            Assert.Equal(_laPerformance.TALLPUP_TECHLEV_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(_laPerformance.VA_INS_TECHLEV_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ProgressScore);
            Assert.Equal(_laPerformance.UCI_INS_TECHLEV_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper);
            Assert.Equal(_laPerformance.LCI_INS_TECHLEV_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower);
            Assert.Equal(_laPerformance.TALLPPE_TECHLEV_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.Result.Points);
            Assert.Equal(_laPerformance.TALLPPEGRD_TECHLEV_NOTDIS_LA_Current, result.NonDisadvantagedStudentsData.LocalAuthority.Result.Grade);

            // NonDisadvantaged students - England
            Assert.Equal(_englandPerformance.TALLPUP_TECHLEV_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(_englandPerformance.VA_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ProgressScore);
            Assert.Equal(_englandPerformance.UCI_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ConfidenceLevelUpper);
            Assert.Equal(_englandPerformance.LCI_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ConfidenceLevelLower);
            Assert.Equal(_englandPerformance.TALLPPE_TECHLEV_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(_englandPerformance.TALLPPEGRD_TECHLEV_NOTDIS_Eng_Current, result.NonDisadvantagedStudentsData.England.Result.Grade);

            // Retention measures - Tech Levels
            Assert.Equal(_establishmentPerformance.T_INSCOPE_TECHLEV_RET_Est_Current_Num_Coded, result.RetainedAndAssessedData.NumberOfStudents.CurrentYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_TECHLEV_Est_Current_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.CurrentYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_TECHLEV_Est_Previous_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.PreviousYear);
            Assert.Equal(_establishmentPerformance.PT_RET_ASSESSED_TECHLEV_Est_Previous2_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.TwoYearsAgo);

            Assert.Equal(_laPerformance.PT_RET_ASSESSED_TECHLEV_LA_Current_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.CurrentYear);
            Assert.Equal(_laPerformance.PT_RET_ASSESSED_TECHLEV_LA_Previous_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.PreviousYear);
            Assert.Equal(_laPerformance.PT_RET_ASSESSED_TECHLEV_LA_Previous2_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.TwoYearsAgo);

            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_TECHLEV_Eng_Current_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.CurrentYear);
            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_TECHLEV_Eng_Previous_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.PreviousYear);
            Assert.Equal(_englandPerformance.PT_RET_ASSESSED_TECHLEV_Eng_Previous2_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.TwoYearsAgo);
        }
        else if (qualificationLevel == Level3.TLevel)
        {
            Assert.Equal(_establishmentPerformance.TALLPUP_TLEV_Est_Current_Num_Coded, result.TotalNoOfStudentCompletedQualification);
            Assert.Equal(_establishmentPerformance.TALLPUP_TLEV_Est_Current_Num_Coded, result.AverageResult.NumberOfStudents.CurrentYear);
            Assert.Equal(_establishmentPerformance.TALLPUP_TLEV_Est_Previous_Num_Coded, result.AverageResult.NumberOfStudents.PreviousYear);
            Assert.Equal(_establishmentPerformance.TALLPUP_TLEV_Est_Previous2_Num_Coded, result.AverageResult.NumberOfStudents.TwoYearsAgo);
            Assert.Equal(_establishmentPerformance.TALLPPE_TLEV_Est_Current_Num_Coded, result.AverageResult.Establishment.CurrentYear.Points);
            Assert.Equal(_establishmentPerformance.TALLPPE_TLEV_Est_Previous_Num_Coded, result.AverageResult.Establishment.PreviousYear!.Points);
            Assert.Equal(_establishmentPerformance.TALLPPE_TLEV_Est_Previous2_Num_Coded, result.AverageResult.Establishment.TwoYearsAgo!.Points);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_TLEV_Est_Current, result.AverageResult.Establishment.CurrentYear.Grade);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_TLEV_Est_Previous, result.AverageResult.Establishment.PreviousYear!.Grade);
            Assert.Equal(_establishmentPerformance.TALLPPEGRD_TLEV_Est_Previous2, result.AverageResult.Establishment.TwoYearsAgo!.Grade);
            Assert.Equal(_laPerformance.TALLPPE_TLEV_LA_Current_Num_Coded, result.AverageResult.LocalAuthority.CurrentYear.Points);
            Assert.Equal(_laPerformance.TALLPPE_TLEV_LA_Previous_Num_Coded, result.AverageResult.LocalAuthority.PreviousYear!.Points);
            Assert.Equal(_laPerformance.TALLPPE_TLEV_LA_Previous2_Num_Coded, result.AverageResult.LocalAuthority.TwoYearsAgo!.Points);
            Assert.Equal(_laPerformance.TALLPPEGRD_TLEV_LA_Current, result.AverageResult.LocalAuthority.CurrentYear.Grade);
            Assert.Equal(_englandPerformance.TALLPPE_TLEV_Eng_Current_Num_Coded, result.AverageResult.England.CurrentYear.Points);
            Assert.Equal(_englandPerformance.TALLPPEGRD_TLEV_Eng_Current, result.AverageResult.England.CurrentYear.Grade);
            Assert.Equal(_establishmentPerformance.TALLPUP_TLEV_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.NumberOfStudents);
            Assert.Equal(_establishmentPerformance.TALLPPE_TLEV_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment.Result.Points);
            Assert.Equal(_laPerformance.TALLPUP_TLEV_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(_laPerformance.TALLPPEGRD_TLEV_DIS_LA_Current, result.DisadvantagedStudentsData.LocalAuthority.Result.Grade);
            Assert.Equal(_englandPerformance.TALLPUP_TLEV_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(_englandPerformance.TALLPPE_TLEV_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(_laPerformance.TALLPUP_TLEV_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(_englandPerformance.TALLPPEGRD_TLEV_NOTDIS_Eng_Current, result.NonDisadvantagedStudentsData.England.Result.Grade);
        }
    }

    private void SetupData(bool isAlevelQual, bool isAcademicQual)
    {
        _mockEstablishmentService
            .Setup(r => r.GetEstablishmentMinimumAsync(fakeEstablishment.URN, It.IsAny<CancellationToken>()))
            .ReturnsAsync(fakeEstablishment);

        _establishmentPerformance = new KS5EstablishmentPerformance
        {
            Id = fakeEstablishment.URN,
            PROGRESS_SIGNIFICANCE_ALEV_Est_Current = new CodedString("Significant", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_ALEV_Est_Previous = new CodedString("Not significant", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_ALEV_Est_Previous2 = new CodedString("Significant", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_ACAD_Est_Current = new CodedString("Above average", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_ACAD_Est_Previous = new CodedString("Average", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_ACAD_Est_Previous2 = new CodedString("Below average", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_AGEN_Est_Current = new CodedString("Positive", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_AGEN_Est_Previous = new CodedString("Neutral", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_AGEN_Est_Previous2 = new CodedString("Negative", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_TECHLEV_Est_Current = new CodedString("High", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_TECHLEV_Est_Previous = new CodedString("Mid", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_TECHLEV_Est_Previous2 = new CodedString("Low", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_TLEV_Est_Current = new CodedString("T current", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_TLEV_Est_Previous = new CodedString("T previous", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_TLEV_Est_Previous2 = new CodedString("T previous2", string.Empty, string.Empty),
            TALLPUP_ALEV_1618_Est_Current_Num_Coded = new CodedDouble(150, string.Empty, string.Empty),
            TALLPUP_ALEV_1618_Est_Previous_Num_Coded = new CodedDouble(120, string.Empty, string.Empty),
            TALLPUP_ALEV_1618_Est_Previous2_Num_Coded = new CodedDouble(170, string.Empty, string.Empty),

            VA_INS_ALEV_Est_Current_Num_Coded = new CodedDouble(75.15, string.Empty, string.Empty),
            PROGRESS_BAND_ALEV_Est_Current = new CodedString("Average", string.Empty, string.Empty),
            UCI_INS_ALEV_Est_Current_Num_Coded = new CodedDouble(5, string.Empty, string.Empty),
            LCI_INS_ALEV_Est_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_Est_Current_Num_Coded = new CodedDouble(15.57, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_Est_Previous_Num_Coded = new CodedDouble(13.15, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_Est_Previous2_Num_Coded = new CodedDouble(20.13, string.Empty, string.Empty),

            TALLPPEGRD_ALEV_1618_Est_Current = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_ALEV_1618_Est_Previous = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_ALEV_1618_Est_Previous2 = new CodedString("A", string.Empty, string.Empty),

            TALLPUP_ACAD_1618_Est_Current_Num_Coded = new CodedDouble(125, string.Empty, string.Empty),
            TALLPUP_ACAD_1618_Est_Previous_Num_Coded = new CodedDouble(67, string.Empty, string.Empty),
            TALLPUP_ACAD_1618_Est_Previous2_Num_Coded = new CodedDouble(59, string.Empty, string.Empty),
            VA_INS_ACAD_Est_Current_Num_Coded = new CodedDouble(50.55, string.Empty, string.Empty),
            PROGRESS_BAND_ACAD_Est_Current = new CodedString("Below Average", string.Empty, string.Empty),
            UCI_INS_ACAD_Est_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_ACAD_Est_Current_Num_Coded = new CodedDouble(0.5, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_Est_Current_Num_Coded = new CodedDouble(19.46, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_Est_Previous_Num_Coded = new CodedDouble(12.39, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_Est_Previous2_Num_Coded = new CodedDouble(23.75, string.Empty, string.Empty),

            TALLPPEGRD_ACAD_1618_Est_Current = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_ACAD_1618_Est_Previous = new CodedString("A", string.Empty, string.Empty),
            TALLPPEGRD_ACAD_1618_Est_Previous2 = new CodedString("C", string.Empty, string.Empty),

            TALLPUP_AGEN_Est_Current_Num_Coded = new CodedDouble(45, string.Empty, string.Empty),
            TALLPUP_AGEN_Est_Previous_Num_Coded = new CodedDouble(97, string.Empty, string.Empty),
            TALLPUP_AGEN_Est_Previous2_Num_Coded = new CodedDouble(55, string.Empty, string.Empty),
            VA_INS_AGEN_Est_Current_Num_Coded = new CodedDouble(66.29, string.Empty, string.Empty),
            PROGRESS_BAND_AGEN_Est_Current = new CodedString("Average", string.Empty, string.Empty),
            UCI_INS_AGEN_Est_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_AGEN_Est_Current_Num_Coded = new CodedDouble(0.2, string.Empty, string.Empty),
            TALLPPE_AGEN_Est_Current_Num_Coded = new CodedDouble(22.77, string.Empty, string.Empty),
            TALLPPE_AGEN_Est_Previous_Num_Coded = new CodedDouble(20.39, string.Empty, string.Empty),
            TALLPPE_AGEN_Est_Previous2_Num_Coded = new CodedDouble(25.78, string.Empty, string.Empty),

            TALLPPEGRD_AGEN_Est_Current = new CodedString("A", string.Empty, string.Empty),
            TALLPPEGRD_AGEN_Est_Previous = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_AGEN_Est_Previous2 = new CodedString("B", string.Empty, string.Empty),

            TALLPUP_TECHLEV_Est_Current_Num_Coded = new CodedDouble(55, string.Empty, string.Empty),
            TALLPUP_TECHLEV_Est_Previous_Num_Coded = new CodedDouble(79, string.Empty, string.Empty),
            TALLPUP_TECHLEV_Est_Previous2_Num_Coded = new CodedDouble(35, string.Empty, string.Empty),
            VA_INS_TECHLEV_Est_Current_Num_Coded = new CodedDouble(61.55, string.Empty, string.Empty),
            PROGRESS_BAND_TECHLEV_Est_Current = new CodedString("Average", string.Empty, string.Empty),
            UCI_INS_TECHLEV_Est_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            LCI_INS_TECHLEV_Est_Current_Num_Coded = new CodedDouble(0.3, string.Empty, string.Empty),
            TALLPPE_TECHLEV_Est_Current_Num_Coded = new CodedDouble(15.23, string.Empty, string.Empty),
            TALLPPE_TECHLEV_Est_Previous_Num_Coded = new CodedDouble(29.69, string.Empty, string.Empty),
            TALLPPE_TECHLEV_Est_Previous2_Num_Coded = new CodedDouble(23.13, string.Empty, string.Empty),

            TALLPPEGRD_TECHLEV_Est_Current = new CodedString("A", string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_Est_Previous = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_Est_Previous2 = new CodedString("C", string.Empty, string.Empty),

            TALLPUP_TLEV_Est_Current_Num_Coded = new CodedDouble(48, string.Empty, string.Empty),
            TALLPUP_TLEV_Est_Previous_Num_Coded = new CodedDouble(38, string.Empty, string.Empty),
            TALLPUP_TLEV_Est_Previous2_Num_Coded = new CodedDouble(30, string.Empty, string.Empty),
            TALLPPE_TLEV_Est_Current_Num_Coded = new CodedDouble(29.8, string.Empty, string.Empty),
            TALLPPE_TLEV_Est_Previous_Num_Coded = new CodedDouble(25.4, string.Empty, string.Empty),
            TALLPPE_TLEV_Est_Previous2_Num_Coded = new CodedDouble(20.1, string.Empty, string.Empty),
            TALLPPEGRD_TLEV_Est_Current = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_TLEV_Est_Previous = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_TLEV_Est_Previous2 = new CodedString("D", string.Empty, string.Empty),
            TALLPUP_TLEV_DIS_Est_Current_Num_Coded = new CodedDouble(16, string.Empty, string.Empty),
            TALLPPE_TLEV_DIS_Est_Current_Num_Coded = new CodedDouble(28.1, string.Empty, string.Empty),
            TALLPPEGRD_TLEV_DIS_Est_Current = new CodedString("C", string.Empty, string.Empty),

            TINCLUDE_B3_Est_Current_Num_Coded = isAlevelQual ? new CodedDouble(100, string.Empty, string.Empty) : CodedDouble.Empty,
            TB3PTSE_Est_Current_Num_Coded = isAlevelQual ? new CodedDouble(85.27, string.Empty, string.Empty) : CodedDouble.Empty,
            TB3PTSE_GRD_Est_Current = isAlevelQual ? new CodedString("A", string.Empty, string.Empty) : CodedString.Empty,

            L3M_PER_Est_Current_Pct_Coded = isAcademicQual ? new CodedDouble(79.74, string.Empty, string.Empty) : CodedDouble.Empty,

            // A Levels - Disadvantaged
            TALLPUP_ALEV_1618_DIS_Est_Current_Num_Coded = new CodedDouble(130, string.Empty, string.Empty),
            VA_INS_ALEV_DIS_Est_Current_Num_Coded = new CodedDouble(79.26, string.Empty, string.Empty),
            UCI_INS_ALEV_DIS_Est_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_ALEV_DIS_Est_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_DIS_Est_Current_Num_Coded = new CodedDouble(20.13, string.Empty, string.Empty),
            TALLPPEGRD_ALEV_DIS_Est_Current = new CodedString("A", string.Empty, string.Empty),

            // Academic Qualfications - Disadvantaged
            TALLPUP_ACAD_1618_DIS_Est_Current_Num_Coded = new CodedDouble(250, string.Empty, string.Empty),
            VA_INS_ACAD_DIS_Est_Current_Num_Coded = new CodedDouble(89.19, string.Empty, string.Empty),
            UCI_INS_ACAD_DIS_Est_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            LCI_INS_ACAD_DIS_Est_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_DIS_Est_Current_Num_Coded = new CodedDouble(10.39, string.Empty, string.Empty),
            TALLPPEGRD_ACAD_DIS_Est_Current = new CodedString("A", string.Empty, string.Empty),

            // Applied general Qualfications - Disadvantaged
            TALLPUP_AGEN_DIS_Est_Current_Num_Coded = new CodedDouble(190, string.Empty, string.Empty),
            VA_INS_AGEN_DIS_Est_Current_Num_Coded = new CodedDouble(53.46, string.Empty, string.Empty),
            UCI_INS_AGEN_DIS_Est_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_AGEN_DIS_Est_Current_Num_Coded = new CodedDouble(0.5, string.Empty, string.Empty),
            TALLPPE_AGEN_DIS_Est_Current_Num_Coded = new CodedDouble(11.87, string.Empty, string.Empty),
            TALLPPEGRD_AGEN_DIS_Est_Current = new CodedString("B", string.Empty, string.Empty),

            // Tech Levels - Disadvantaged
            TALLPUP_TECHLEV_DIS_Est_Current_Num_Coded = new CodedDouble(225, string.Empty, string.Empty),
            VA_INS_TECHLEV_DIS_Est_Current_Num_Coded = new CodedDouble(51.14, string.Empty, string.Empty),
            UCI_INS_TECHLEV_DIS_Est_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_TECHLEV_DIS_Est_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_TECHLEV_DIS_Est_Current_Num_Coded = new CodedDouble(12.56, string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_DIS_Est_Current = new CodedString("B", string.Empty, string.Empty),

            // Retention measures
            // A Levels
            T_INSCOPE_ALEV_RET_Est_Current_Num_Coded = new CodedDouble(200, string.Empty, string.Empty),
            PT_RET_ASSESSED_ALEV_Est_Current_Pct_Coded = new CodedDouble(55.19, string.Empty, string.Empty),
            PT_RET_ASSESSED_ALEV_Est_Previous_Pct_Coded = new CodedDouble(65.89, string.Empty, string.Empty),
            PT_RET_ASSESSED_ALEV_Est_Previous2_Pct_Coded = new CodedDouble(70.57, string.Empty, string.Empty),

            // Academic qualifications
            T_INSCOPE_ACAD_RET_Est_Current_Num_Coded = new CodedDouble(150, string.Empty, string.Empty),
            PT_RET_ASSESSED_ACAD_Est_Current_Pct_Coded = new CodedDouble(66.59, string.Empty, string.Empty),
            PT_RET_ASSESSED_ACAD_Est_Previous_Pct_Coded = new CodedDouble(61.13, string.Empty, string.Empty),
            PT_RET_ASSESSED_ACAD_Est_Previous2_Pct_Coded = new CodedDouble(55.79, string.Empty, string.Empty),

            // Applied general qualifications
            T_INSCOPE_AGEN_RET_Est_Current_Num_Coded = new CodedDouble(175, string.Empty, string.Empty),
            PT_RET_ASSESSED_AGEN_Est_Current_Pct_Coded = new CodedDouble(61.33, string.Empty, string.Empty),
            PT_RET_ASSESSED_AGEN_Est_Previous_Pct_Coded = new CodedDouble(63.19, string.Empty, string.Empty),
            PT_RET_ASSESSED_AGEN_Est_Previous2_Pct_Coded = new CodedDouble(59.55, string.Empty, string.Empty),

            // Tech Levels
            T_INSCOPE_TECHLEV_RET_Est_Current_Num_Coded = new CodedDouble(155, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_Est_Current_Pct_Coded = new CodedDouble(51.33, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_Est_Previous_Pct_Coded = new CodedDouble(53.19, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_Est_Previous2_Pct_Coded = new CodedDouble(69.55, string.Empty, string.Empty),
        };

        _englandPerformance = new KS5EnglandPerformance
        {
            Id = fakeEstablishment.LAId,
            VA_INS_ALEV_Eng_Current_Num_Coded = new CodedDouble(85.75, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_Eng_Current_Num_Coded = new CodedDouble(25.79, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_Eng_Previous_Num_Coded = new CodedDouble(35.15, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_Eng_Previous2_Num_Coded = new CodedDouble(27.45, string.Empty, string.Empty),
            ProgBand_Alev_Band1_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(10),
            ProgBand_Alev_Band2_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(20),
            ProgBand_Alev_Band3_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(30),
            ProgBand_Alev_Band4_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(40),
            ProgBand_Alev_Band5_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(0),

            TALLPPEGRD_ALEV_1618_Eng_Current = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_ALEV_1618_Eng_Previous = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_ALEV_1618_Eng_Previous2 = new CodedString("A", string.Empty, string.Empty),

            VA_INS_ACAD_Eng_Current_Num_Coded = new CodedDouble(67.35, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_Eng_Current_Num_Coded = new CodedDouble(39.47, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_Eng_Previous_Num_Coded = new CodedDouble(32.79, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_Eng_Previous2_Num_Coded = new CodedDouble(25.39, string.Empty, string.Empty),

            TALLPPEGRD_ACAD_1618_Eng_Current = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_ACAD_1618_Eng_Previous = new CodedString("A", string.Empty, string.Empty),
            TALLPPEGRD_ACAD_1618_Eng_Previous2 = new CodedString("B", string.Empty, string.Empty),

            VA_INS_AGEN_Eng_Current_Num_Coded = new CodedDouble(77.66, string.Empty, string.Empty),
            TALLPPE_AGEN_Eng_Current_Num_Coded = new CodedDouble(33.24, string.Empty, string.Empty),
            TALLPPE_AGEN_Eng_Previous_Num_Coded = new CodedDouble(39.45, string.Empty, string.Empty),
            TALLPPE_AGEN_Eng_Previous2_Num_Coded = new CodedDouble(29.31, string.Empty, string.Empty),
            ProgBand_Agen_Band1_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(10),
            ProgBand_Agen_Band2_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(20),
            ProgBand_Agen_Band3_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(30),
            ProgBand_Agen_Band4_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(40),
            ProgBand_Agen_Band5_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(0),

            TALLPPEGRD_AGEN_Eng_Current = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_AGEN_Eng_Previous = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_AGEN_Eng_Previous2 = new CodedString("A", string.Empty, string.Empty),

            VA_INS_TECHLEV_Eng_Current_Num_Coded = new CodedDouble(59.56, string.Empty, string.Empty),
            TALLPPE_TECHLEV_Eng_Current_Num_Coded = new CodedDouble(35.11, string.Empty, string.Empty),
            TALLPPE_TECHLEV_Eng_Previous_Num_Coded = new CodedDouble(55.14, string.Empty, string.Empty),
            TALLPPE_TECHLEV_Eng_Previous2_Num_Coded = new CodedDouble(35.78, string.Empty, string.Empty),
            ProgBand_TECHLEV_Band1_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(10),
            ProgBand_TECHLEV_Band2_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(20),
            ProgBand_TECHLEV_Band3_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(30),
            ProgBand_TECHLEV_Band4_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(40),
            ProgBand_TECHLEV_Band5_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(0),

            TALLPPEGRD_TECHLEV_Eng_Current = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_Eng_Previous = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_Eng_Previous2 = new CodedString("A", string.Empty, string.Empty),

            TALLPUP_TLEV_Eng_Current_Num_Coded = new CodedDouble(1200, string.Empty, string.Empty),
            TALLPUP_TLEV_Eng_Previous_Num_Coded = new CodedDouble(1000, string.Empty, string.Empty),
            TALLPPE_TLEV_Eng_Current_Num_Coded = new CodedDouble(31.5, string.Empty, string.Empty),
            TALLPPE_TLEV_Eng_Previous_Num_Coded = new CodedDouble(30.2, string.Empty, string.Empty),
            TALLPPE_TLEV_Eng_Previous2_Num_Coded = new CodedDouble(28.7, string.Empty, string.Empty),
            TALLPPEGRD_TLEV_Eng_Current = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_TLEV_Eng_Previous = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_TLEV_Eng_Previous2 = new CodedString("D", string.Empty, string.Empty),
            TALLPUP_TLEV_DIS_Eng_Current_Num_Coded = new CodedDouble(350, string.Empty, string.Empty),
            TALLPPE_TLEV_DIS_Eng_Current_Num_Coded = new CodedDouble(29.1, string.Empty, string.Empty),
            TALLPPEGRD_TLEV_DIS_Eng_Current = new CodedString("C", string.Empty, string.Empty),
            TALLPUP_TLEV_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(750, string.Empty, string.Empty),
            TALLPPE_TLEV_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(33.1, string.Empty, string.Empty),
            TALLPPEGRD_TLEV_NOTDIS_Eng_Current = new CodedString("B", string.Empty, string.Empty),

            TB3PTSE_Eng_Current_Num_Coded = isAlevelQual ? new CodedDouble(79.19, string.Empty, string.Empty) : CodedDouble.Empty,
            TB3PTSE_GRD_Eng_Current = isAlevelQual ? new CodedString("A", string.Empty, string.Empty) : CodedString.Empty,

            L3M_PER_Eng_Current_Pct_Coded = isAcademicQual ? new CodedDouble(67.58, string.Empty, string.Empty) : CodedDouble.Empty,

            // A Levels - Disadvantaged
            TALLPUP_ALEV_1618_DIS_Eng_Current_Num_Coded = new CodedDouble(135, string.Empty, string.Empty),
            VA_INS_ALEV_DIS_Eng_Current_Num_Coded = new CodedDouble(67.78, string.Empty, string.Empty),
            UCI_INS_ALEV_DIS_Eng_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            LCI_INS_ALEV_DIS_Eng_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_DIS_Eng_Current_Num_Coded = new CodedDouble(15.69, string.Empty, string.Empty),
            TALLPPEGRD_ALEV_DIS_Eng_Current = new CodedString("B", string.Empty, string.Empty),

            // A Levels - Non-Disadvantaged
            TALLPUP_ALEV_1618_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(95, string.Empty, string.Empty),
            VA_INS_ALEV_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(71.13, string.Empty, string.Empty),
            UCI_INS_ALEV_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_ALEV_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(18.27, string.Empty, string.Empty),
            TALLPPEGRD_ALEV_NOTDIS_Eng_Current = new CodedString("A", string.Empty, string.Empty),

            // Academic Qualfications - Disadvantaged
            TALLPUP_ACAD_1618_DIS_Eng_Current_Num_Coded = new CodedDouble(290, string.Empty, string.Empty),
            VA_INS_ACAD_DIS_Eng_Current_Num_Coded = new CodedDouble(57.89, string.Empty, string.Empty),
            UCI_INS_ACAD_DIS_Eng_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_ACAD_DIS_Eng_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_DIS_Eng_Current_Num_Coded = new CodedDouble(25.78, string.Empty, string.Empty),
            TALLPPEGRD_ACAD_DIS_Eng_Current = new CodedString("B", string.Empty, string.Empty),

            // Academic Qualfications - Non-Disadvantaged
            TALLPUP_ACAD_1618_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(187, string.Empty, string.Empty),
            VA_INS_ACAD_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(65.45, string.Empty, string.Empty),
            UCI_INS_ACAD_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            LCI_INS_ACAD_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(38.95, string.Empty, string.Empty),
            TALLPPEGRD_ACAD_NOTDIS_Eng_Current = new CodedString("B", string.Empty, string.Empty),

            // Applied general Qualfications - Disadvantaged
            TALLPUP_AGEN_DIS_Eng_Current_Num_Coded = new CodedDouble(195, string.Empty, string.Empty),
            VA_INS_AGEN_DIS_Eng_Current_Num_Coded = new CodedDouble(51.77, string.Empty, string.Empty),
            UCI_INS_AGEN_DIS_Eng_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            LCI_INS_AGEN_DIS_Eng_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_AGEN_DIS_Eng_Current_Num_Coded = new CodedDouble(21.56, string.Empty, string.Empty),
            TALLPPEGRD_AGEN_DIS_Eng_Current = new CodedString("B", string.Empty, string.Empty),

            // Applied general Qualfications - Non-Disadvantaged
            TALLPUP_AGEN_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(205, string.Empty, string.Empty),
            VA_INS_AGEN_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(79.32, string.Empty, string.Empty),
            UCI_INS_AGEN_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(2.5, string.Empty, string.Empty),
            LCI_INS_AGEN_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_AGEN_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(31.74, string.Empty, string.Empty),
            TALLPPEGRD_AGEN_NOTDIS_Eng_Current = new CodedString("A", string.Empty, string.Empty),

            // Tech Levels - Disadvantaged
            TALLPUP_TECHLEV_DIS_Eng_Current_Num_Coded = new CodedDouble(170, string.Empty, string.Empty),
            VA_INS_TECHLEV_DIS_Eng_Current_Num_Coded = new CodedDouble(55.13, string.Empty, string.Empty),
            UCI_INS_TECHLEV_DIS_Eng_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_TECHLEV_DIS_Eng_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            TALLPPE_TECHLEV_DIS_Eng_Current_Num_Coded = new CodedDouble(25.39, string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_DIS_Eng_Current = new CodedString("B", string.Empty, string.Empty),

            // Tech Levels - Non-Disadvantaged
            TALLPUP_TECHLEV_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(230, string.Empty, string.Empty),
            VA_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(81.55, string.Empty, string.Empty),
            UCI_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            LCI_INS_TECHLEV_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_TECHLEV_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(35.11, string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_NOTDIS_Eng_Current = new CodedString("A", string.Empty, string.Empty),

            // Retention measures - A Levels
            PT_RET_ASSESSED_ALEV_Eng_Current_Pct_Coded = new CodedDouble(67.56, string.Empty, string.Empty),
            PT_RET_ASSESSED_ALEV_Eng_Previous_Pct_Coded = new CodedDouble(53.47, string.Empty, string.Empty),
            PT_RET_ASSESSED_ALEV_Eng_Previous2_Pct_Coded = new CodedDouble(85.12, string.Empty, string.Empty),

            // Retention measures - Academic qualifications
            PT_RET_ASSESSED_ACAD_Eng_Current_Pct_Coded = new CodedDouble(51.55, string.Empty, string.Empty),
            PT_RET_ASSESSED_ACAD_Eng_Previous_Pct_Coded = new CodedDouble(57.13, string.Empty, string.Empty),
            PT_RET_ASSESSED_ACAD_Eng_Previous2_Pct_Coded = new CodedDouble(67.36, string.Empty, string.Empty),

            // Retention measures - Applied general qualifications
            PT_RET_ASSESSED_AGEN_Eng_Current_Pct_Coded = new CodedDouble(53.11, string.Empty, string.Empty),
            PT_RET_ASSESSED_AGEN_Eng_Previous_Pct_Coded = new CodedDouble(55.56, string.Empty, string.Empty),
            PT_RET_ASSESSED_AGEN_Eng_Previous2_Pct_Coded = new CodedDouble(63.78, string.Empty, string.Empty),

            // Retention measures - Tech Levels
            PT_RET_ASSESSED_TECHLEV_Eng_Current_Pct_Coded = new CodedDouble(65.39, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_Eng_Previous_Pct_Coded = new CodedDouble(61.74, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_Eng_Previous2_Pct_Coded = new CodedDouble(62.55, string.Empty, string.Empty),
        };

        _laPerformance = new KS5LAPerformance
        {
            TALLPPE_ALEV_1618_LA_Current_Num_Coded = new CodedDouble(20.59, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_LA_Previous_Num_Coded = new CodedDouble(30.17, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_LA_Previous2_Num_Coded = new CodedDouble(35.25, string.Empty, string.Empty),

            TALLPPEGRD_ALEV_1618_LA_Current = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_ALEV_1618_LA_Previous = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_ALEV_1618_LA_Previous2 = new CodedString("A", string.Empty, string.Empty),

            TALLPPE_ACAD_1618_LA_Current_Num_Coded = new CodedDouble(55.23, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_LA_Previous_Num_Coded = new CodedDouble(31.55, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_LA_Previous2_Num_Coded = new CodedDouble(71.35, string.Empty, string.Empty),

            TALLPPEGRD_ACAD_1618_LA_Current = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_ACAD_1618_LA_Previous = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_ACAD_1618_LA_Previous2 = new CodedString("A", string.Empty, string.Empty),

            TALLPPE_AGEN_LA_Current_Num_Coded = new CodedDouble(47.53, string.Empty, string.Empty),
            TALLPPE_AGEN_LA_Previous_Num_Coded = new CodedDouble(39.12, string.Empty, string.Empty),
            TALLPPE_AGEN_LA_Previous2_Num_Coded = new CodedDouble(45.74, string.Empty, string.Empty),

            TALLPPEGRD_AGEN_LA_Current = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_AGEN_LA_Previous = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_AGEN_LA_Previous2 = new CodedString("B", string.Empty, string.Empty),

            TALLPPE_TECHLEV_LA_Current_Num_Coded = new CodedDouble(21.85, string.Empty, string.Empty),
            TALLPPE_TECHLEV_LA_Previous_Num_Coded = new CodedDouble(37.55, string.Empty, string.Empty),
            TALLPPE_TECHLEV_LA_Previous2_Num_Coded = new CodedDouble(19.27, string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_LA_Current = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_LA_Previous = new CodedString("A", string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_LA_Previous2 = new CodedString("B", string.Empty, string.Empty),
            TALLPUP_TLEV_LA_Current_Num_Coded = new CodedDouble(160, string.Empty, string.Empty),
            TALLPPE_TLEV_LA_Current_Num_Coded = new CodedDouble(30.5, string.Empty, string.Empty),
            TALLPPE_TLEV_LA_Previous_Num_Coded = new CodedDouble(28.4, string.Empty, string.Empty),
            TALLPPE_TLEV_LA_Previous2_Num_Coded = new CodedDouble(26.9, string.Empty, string.Empty),
            TALLPPEGRD_TLEV_LA_Current = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_TLEV_LA_Previous = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_TLEV_LA_Previous2 = new CodedString("D", string.Empty, string.Empty),
            TALLPUP_TLEV_DIS_LA_Current_Num_Coded = new CodedDouble(45, string.Empty, string.Empty),
            TALLPPE_TLEV_DIS_LA_Current_Num_Coded = new CodedDouble(27.5, string.Empty, string.Empty),
            TALLPPEGRD_TLEV_DIS_LA_Current = new CodedString("C", string.Empty, string.Empty),
            TALLPUP_TLEV_NOTDIS_LA_Current_Num_Coded = new CodedDouble(105, string.Empty, string.Empty),
            TALLPPE_TLEV_NOTDIS_LA_Current_Num_Coded = new CodedDouble(32.5, string.Empty, string.Empty),
            TALLPPEGRD_TLEV_NOTDIS_LA_Current = new CodedString("B", string.Empty, string.Empty),
            TB3PTSE_LA_Current_Num_Coded = isAlevelQual ? new CodedDouble(25.19, string.Empty, string.Empty) : CodedDouble.Empty,
            TB3PTSE_GRD_LA_Current = isAlevelQual ? new CodedString("C", string.Empty, string.Empty) : CodedString.Empty,
            L3M_PER_LA_Current_Pct_Coded = isAcademicQual ? new CodedDouble(67.58, string.Empty, string.Empty) : CodedDouble.Empty,

            // A Levels - Disadvantaged
            TALLPUP_ALEV_1618_DIS_LA_Current_Num_Coded = new CodedDouble(110, string.Empty, string.Empty),
            VA_INS_ALEV_DIS_LA_Current_Num_Coded = new CodedDouble(55.11, string.Empty, string.Empty),
            UCI_INS_ALEV_DIS_LA_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_ALEV_DIS_LA_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_DIS_LA_Current_Num_Coded = new CodedDouble(16.19, string.Empty, string.Empty),
            TALLPPEGRD_ALEV_DIS_LA_Current = new CodedString("B", string.Empty, string.Empty),

            // A Levels - Non-Disadvantaged
            TALLPUP_ALEV_1618_NOTDIS_LA_Current_Num_Coded = new CodedDouble(80, string.Empty, string.Empty),
            VA_INS_ALEV_NOTDIS_LA_Current_Num_Coded = new CodedDouble(70.11, string.Empty, string.Empty),
            UCI_INS_ALEV_NOTDIS_LA_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_ALEV_NOTDIS_LA_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_ALEV_1618_NOTDIS_LA_Current_Num_Coded = new CodedDouble(19.71, string.Empty, string.Empty),
            TALLPPEGRD_ALEV_NOTDIS_LA_Current = new CodedString("B", string.Empty, string.Empty),

            // Academic Qualfications - Disadvantaged
            TALLPUP_ACAD_1618_DIS_LA_Current_Num_Coded = new CodedDouble(352, string.Empty, string.Empty),
            VA_INS_ACAD_DIS_LA_Current_Num_Coded = new CodedDouble(43.56, string.Empty, string.Empty),
            UCI_INS_ACAD_DIS_LA_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_ACAD_DIS_LA_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_DIS_LA_Current_Num_Coded = new CodedDouble(15.25, string.Empty, string.Empty),
            TALLPPEGRD_ACAD_DIS_LA_Current = new CodedString("B", string.Empty, string.Empty),

            // Academic Qualfications - Non-Disadvantaged
            TALLPUP_ACAD_1618_NOTDIS_LA_Current_Num_Coded = new CodedDouble(180, string.Empty, string.Empty),
            VA_INS_ACAD_NOTDIS_LA_Current_Num_Coded = new CodedDouble(81.54, string.Empty, string.Empty),
            UCI_INS_ACAD_NOTDIS_LA_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_ACAD_NOTDIS_LA_Current_Num_Coded = new CodedDouble(0.5, string.Empty, string.Empty),
            TALLPPE_ACAD_1618_NOTDIS_LA_Current_Num_Coded = new CodedDouble(17.32, string.Empty, string.Empty),
            TALLPPEGRD_ACAD_NOTDIS_LA_Current = new CodedString("A", string.Empty, string.Empty),

            // Applied general Qualfications - Disadvantaged
            TALLPUP_AGEN_DIS_LA_Current_Num_Coded = new CodedDouble(245, string.Empty, string.Empty),
            VA_INS_AGEN_DIS_LA_Current_Num_Coded = new CodedDouble(33.15, string.Empty, string.Empty),
            UCI_INS_AGEN_DIS_LA_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            LCI_INS_AGEN_DIS_LA_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_AGEN_DIS_LA_Current_Num_Coded = new CodedDouble(17.25, string.Empty, string.Empty),
            TALLPPEGRD_AGEN_DIS_LA_Current = new CodedString("C", string.Empty, string.Empty),

            // Applied general Qualfications - Non-Disadvantaged
            TALLPUP_AGEN_NOTDIS_LA_Current_Num_Coded = new CodedDouble(160, string.Empty, string.Empty),
            VA_INS_AGEN_NOTDIS_LA_Current_Num_Coded = new CodedDouble(83.12, string.Empty, string.Empty),
            UCI_INS_AGEN_NOTDIS_LA_Current_Num_Coded = new CodedDouble(3, string.Empty, string.Empty),
            LCI_INS_AGEN_NOTDIS_LA_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_AGEN_NOTDIS_LA_Current_Num_Coded = new CodedDouble(15.33, string.Empty, string.Empty),
            TALLPPEGRD_AGEN_NOTDIS_LA_Current = new CodedString("A", string.Empty, string.Empty),

            // Tech Levels - Disadvantaged
            TALLPUP_TECHLEV_DIS_LA_Current_Num_Coded = new CodedDouble(295, string.Empty, string.Empty),
            VA_INS_TECHLEV_DIS_LA_Current_Num_Coded = new CodedDouble(37.42, string.Empty, string.Empty),
            UCI_INS_TECHLEV_DIS_LA_Current_Num_Coded = new CodedDouble(2.5, string.Empty, string.Empty),
            LCI_INS_TECHLEV_DIS_LA_Current_Num_Coded = new CodedDouble(1.5, string.Empty, string.Empty),
            TALLPPE_TECHLEV_DIS_LA_Current_Num_Coded = new CodedDouble(13.96, string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_DIS_LA_Current = new CodedString("C", string.Empty, string.Empty),

            // Tech Levels - Non-Disadvantaged
            TALLPUP_TECHLEV_NOTDIS_LA_Current_Num_Coded = new CodedDouble(170, string.Empty, string.Empty),
            VA_INS_TECHLEV_NOTDIS_LA_Current_Num_Coded = new CodedDouble(81.59, string.Empty, string.Empty),
            UCI_INS_TECHLEV_NOTDIS_LA_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            LCI_INS_TECHLEV_NOTDIS_LA_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_TECHLEV_NOTDIS_LA_Current_Num_Coded = new CodedDouble(11.79, string.Empty, string.Empty),
            TALLPPEGRD_TECHLEV_NOTDIS_LA_Current = new CodedString("A", string.Empty, string.Empty),

            // Retention measures - A Levels
            PT_RET_ASSESSED_ALEV_LA_Current_Pct_Coded = new CodedDouble(72.33, string.Empty, string.Empty),
            PT_RET_ASSESSED_ALEV_LA_Previous_Pct_Coded = new CodedDouble(69.78, string.Empty, string.Empty),
            PT_RET_ASSESSED_ALEV_LA_Previous2_Pct_Coded = new CodedDouble(55.29, string.Empty, string.Empty),

            // Retention measures - Academic qualifications
            PT_RET_ASSESSED_ACAD_LA_Current_Pct_Coded = new CodedDouble(81.77, string.Empty, string.Empty),
            PT_RET_ASSESSED_ACAD_LA_Previous_Pct_Coded = new CodedDouble(77.15, string.Empty, string.Empty),
            PT_RET_ASSESSED_ACAD_LA_Previous2_Pct_Coded = new CodedDouble(61.45, string.Empty, string.Empty),

            // Retention measures - Applied general qualifications
            PT_RET_ASSESSED_AGEN_LA_Current_Pct_Coded = new CodedDouble(85.89, string.Empty, string.Empty),
            PT_RET_ASSESSED_AGEN_LA_Previous_Pct_Coded = new CodedDouble(75.37, string.Empty, string.Empty),
            PT_RET_ASSESSED_AGEN_LA_Previous2_Pct_Coded = new CodedDouble(63.27, string.Empty, string.Empty),

            // Retention measures - Tech Levels
            PT_RET_ASSESSED_TECHLEV_LA_Current_Pct_Coded = new CodedDouble(73.17, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_LA_Previous_Pct_Coded = new CodedDouble(71.55, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_LA_Previous2_Pct_Coded = new CodedDouble(69.89, string.Empty, string.Empty),
        };

        _mockKs5PerformanceRepository
            .Setup(r => r.GetEstablishmentPerformanceAsync(fakeEstablishment.URN, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_establishmentPerformance);

        _mockKs5PerformanceRepository
            .Setup(r => r.GetEnglandPerformanceAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_englandPerformance);

        _mockKs5PerformanceRepository
            .Setup(r => r.GetLaPerformanceAsync(fakeEstablishment.LAId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_laPerformance);
    }
}
