using Moq;
using SAPPub.Core.Entities.Performance;
using SAPPub.Core.Enums.KS5Qualifications;
using SAPPub.Core.Interfaces.Repositories.Performance;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.ServiceModels;
using SAPPub.Core.Services.Performance;
using SAPPub.Core.Tests.TestBuilders;
using SAPPub.Core.ValueObjects;

namespace SAPPub.Core.Tests.Services.Performance;

public class Level2QualificationsServiceTests
{
    private readonly Mock<IEstablishmentService> _mockEstablishmentService;
    private readonly Mock<IKs5PerformanceRepository> _mockKs5PerformanceRepository;
    private readonly Level2QualificationsService _service;

    private readonly EstablishmentServiceModel fakeEstablishment = new()
    {
        URN = "123456",
        EstablishmentName = "Test Establishment",
        PhaseOfEducationName = "Secondary School",
        LAName = "Council",
        LAId = "E09000001"
    };

    public Level2QualificationsServiceTests()
    {
        _mockEstablishmentService = new();
        _mockKs5PerformanceRepository = new();

        _service = new Level2QualificationsService(
            _mockEstablishmentService.Object,
            _mockKs5PerformanceRepository.Object);
    }

    [Theory]
    [InlineData(Level2.TechCert)]
    public async Task GetLevel2QualificationDetailsAsync_ShouldReturnEmptyModel_WhenNotFound(Level2 qualificationLevel)
    {
        // Arrange
        _mockEstablishmentService
            .Setup(r => r.GetEstablishmentAsync(fakeEstablishment.URN, It.IsAny<CancellationToken>()))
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
        var result = await _service.GetLevel2QualificationDetailsAsync(fakeEstablishment.URN, qualificationLevel, CancellationToken.None);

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
    [InlineData(Level2.TechCert)]
    public async Task GetLevel2QualificationDetailsAsync_ShouldReturnData(Level2 qualificationLevel)
    {
        // Arrange
        _mockEstablishmentService
            .Setup(r => r.GetEstablishmentAsync(fakeEstablishment.URN, It.IsAny<CancellationToken>()))
            .ReturnsAsync(fakeEstablishment);

        var establishmentPerformance = new KS5EstablishmentPerformance
        {
            Id = fakeEstablishment.URN,
            TALLPUP_TECHCERT_Est_Current_Num_Coded = new CodedDouble(55, string.Empty, string.Empty),
            TALLPUP_TECHCERT_Est_Previous_Num_Coded = new CodedDouble(77, string.Empty, string.Empty),
            TALLPUP_TECHCERT_Est_Previous2_Num_Coded = new CodedDouble(95, string.Empty, string.Empty),
            VA_INS_TECHCERT_Est_Current_Num_Coded = new CodedDouble(61.55, string.Empty, string.Empty),
            PROGRESS_BAND_TECHCERT_Est_Current = new CodedString("Average", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_TECHCERT_Est_Current = new CodedString("Significant", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_TECHCERT_Est_Previous = new CodedString("Not significant", string.Empty, string.Empty),
            PROGRESS_SIGNIFICANCE_TECHCERT_Est_Previous2 = new CodedString("Significant", string.Empty, string.Empty),
            UCI_INS_TECHCERT_Est_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            LCI_INS_TECHCERT_Est_Current_Num_Coded = new CodedDouble(0.3, string.Empty, string.Empty),
            TALLPPE_TECHCERT_Est_Current_Num_Coded = new CodedDouble(15.23, string.Empty, string.Empty),
            TALLPPE_TECHCERT_Est_Previous_Num_Coded = new CodedDouble(29.55, string.Empty, string.Empty),
            TALLPPE_TECHCERT_Est_Previous2_Num_Coded = new CodedDouble(45.97, string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_Est_Current = new CodedString("A", string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_Est_Previous = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_Est_Previous2 = new CodedString("A", string.Empty, string.Empty),

            // Tech certs - Disadvantaged
            TALLPUP_TECHCERT_DIS_Est_Current_Num_Coded = new CodedDouble(310, string.Empty, string.Empty),
            VA_INS_TECHCERT_DIS_Est_Current_Num_Coded = new CodedDouble(59.58, string.Empty, string.Empty),
            UCI_INS_TECHCERT_DIS_Est_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            LCI_INS_TECHCERT_DIS_Est_Current_Num_Coded = new CodedDouble(0.5, string.Empty, string.Empty),
            TALLPPE_TECHCERT_DIS_Est_Current_Num_Coded = new CodedDouble(13.79, string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_DIS_Est_Current = new CodedString("B", string.Empty, string.Empty),

            // Retention measures - Technical Certificates
            T_INSCOPE_TECHCERT_RET_Est_Current_Num_Coded = new CodedDouble(200, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHCERT_Est_Current_Pct_Coded = new CodedDouble(65.12, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHCERT_Est_Previous_Pct_Coded = new CodedDouble(63.97, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHCERT_Est_Previous2_Pct_Coded = new CodedDouble(68.34, string.Empty, string.Empty),
        };

        var englandPerformance = new KS5EnglandPerformance
        {
            Id = fakeEstablishment.LAId,
            VA_INS_TECHCERT_Eng_Current_Num_Coded = new CodedDouble(59.56, string.Empty, string.Empty),
            TALLPPE_TECHCERT_Eng_Current_Num_Coded = new CodedDouble(35.11, string.Empty, string.Empty),
            TALLPPE_TECHCERT_Eng_Previous_Num_Coded = new CodedDouble(47.69, string.Empty, string.Empty),
            TALLPPE_TECHCERT_Eng_Previous2_Num_Coded = new CodedDouble(55.75, string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_Eng_Current = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_Eng_Previous = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_Eng_Previous2 = new CodedString("A", string.Empty, string.Empty),
            ProgBand_Techcert_Band1_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(10),
            ProgBand_Techcert_Band2_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(20),
            ProgBand_Techcert_Band3_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(30),
            ProgBand_Techcert_Band4_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(40),
            ProgBand_Techcert_Band5_Eng_Current_Pct_Coded = CodedDoubleFactory.Create(0),


            // Tech certs - Disadvantaged
            TALLPUP_TECHCERT_DIS_Eng_Current_Num_Coded = new CodedDouble(150, string.Empty, string.Empty),
            VA_INS_TECHCERT_DIS_Eng_Current_Num_Coded = new CodedDouble(51.47, string.Empty, string.Empty),
            UCI_INS_TECHCERT_DIS_Eng_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            LCI_INS_TECHCERT_DIS_Eng_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_TECHCERT_DIS_Eng_Current_Num_Coded = new CodedDouble(21.75, string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_DIS_Eng_Current = new CodedString("C", string.Empty, string.Empty),

            // Tech certs - Non-Disadvantaged
            TALLPUP_TECHCERT_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(220, string.Empty, string.Empty),
            VA_INS_TECHCERT_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(83.79, string.Empty, string.Empty),
            UCI_INS_TECHCERT_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(4, string.Empty, string.Empty),
            LCI_INS_TECHCERT_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_TECHCERT_NOTDIS_Eng_Current_Num_Coded = new CodedDouble(37.53, string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_NOTDIS_Eng_Current = new CodedString("A", string.Empty, string.Empty),

            // Retention measures - Technical Certificates
            PT_RET_ASSESSED_TECHLEV_Eng_Current_Pct_Coded = new CodedDouble(73.48, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_Eng_Previous_Pct_Coded = new CodedDouble(67.49, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_Eng_Previous2_Pct_Coded = new CodedDouble(65.37, string.Empty, string.Empty),
        };

        var laPerformance = new KS5LAPerformance
        {
            TALLPPE_TECHCERT_LA_Current_Num_Coded = new CodedDouble(21.85, string.Empty, string.Empty),
            TALLPPE_TECHCERT_LA_Previous_Num_Coded = new CodedDouble(35.69, string.Empty, string.Empty),
            TALLPPE_TECHCERT_LA_Previous2_Num_Coded = new CodedDouble(40.12, string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_LA_Current = new CodedString("C", string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_LA_Previous = new CodedString("B", string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_LA_Previous2 = new CodedString("A", string.Empty, string.Empty),

            // Tech certs - Disadvantaged
            TALLPUP_TECHCERT_DIS_LA_Current_Num_Coded = new CodedDouble(315, string.Empty, string.Empty),
            VA_INS_TECHCERT_DIS_LA_Current_Num_Coded = new CodedDouble(35.13, string.Empty, string.Empty),
            UCI_INS_TECHCERT_DIS_LA_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            LCI_INS_TECHCERT_DIS_LA_Current_Num_Coded = new CodedDouble(1, string.Empty, string.Empty),
            TALLPPE_TECHCERT_DIS_LA_Current_Num_Coded = new CodedDouble(14.78, string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_DIS_LA_Current = new CodedString("C", string.Empty, string.Empty),

            // Tech certs - Non-Disadvantaged
            TALLPUP_TECHCERT_NOTDIS_LA_Current_Num_Coded = new CodedDouble(195, string.Empty, string.Empty),
            VA_INS_TECHCERT_NOTDIS_LA_Current_Num_Coded = new CodedDouble(89.41, string.Empty, string.Empty),
            UCI_INS_TECHCERT_NOTDIS_LA_Current_Num_Coded = new CodedDouble(4, string.Empty, string.Empty),
            LCI_INS_TECHCERT_NOTDIS_LA_Current_Num_Coded = new CodedDouble(2, string.Empty, string.Empty),
            TALLPPE_TECHCERT_NOTDIS_LA_Current_Num_Coded = new CodedDouble(13.45, string.Empty, string.Empty),
            TALLPPEGRD_TECHCERT_NOTDIS_LA_Current = new CodedString("A", string.Empty, string.Empty),

            // Retention measures - Technical Certificates
            PT_RET_ASSESSED_TECHLEV_LA_Current_Pct_Coded = new CodedDouble(71.45, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_LA_Previous_Pct_Coded = new CodedDouble(75.31, string.Empty, string.Empty),
            PT_RET_ASSESSED_TECHLEV_LA_Previous2_Pct_Coded = new CodedDouble(63.75, string.Empty, string.Empty),
        };

        _mockKs5PerformanceRepository
            .Setup(r => r.GetEstablishmentPerformanceAsync(fakeEstablishment.URN, It.IsAny<CancellationToken>()))
            .ReturnsAsync(establishmentPerformance);

        _mockKs5PerformanceRepository
            .Setup(r => r.GetEnglandPerformanceAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(englandPerformance);

        _mockKs5PerformanceRepository
            .Setup(r => r.GetLaPerformanceAsync(fakeEstablishment.LAId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(laPerformance);

        // Act
        var result = await _service.GetLevel2QualificationDetailsAsync(fakeEstablishment.URN, qualificationLevel, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(fakeEstablishment.URN, result.Urn);
        Assert.Equal(fakeEstablishment.EstablishmentName, result.SchoolName);

        if (qualificationLevel == Level2.TechCert)
        {
            Assert.Equal(establishmentPerformance.TALLPUP_TECHCERT_Est_Current_Num_Coded, result.TotalNoOfStudentCompletedQualification);
            Assert.Equal(establishmentPerformance.VA_INS_TECHCERT_Est_Current_Num_Coded, result.ProgressScore.Score);
            Assert.Equal(establishmentPerformance.PROGRESS_BAND_TECHCERT_Est_Current, result.ProgressScore.BandingRating);
            Assert.Equal(establishmentPerformance.PROGRESS_SIGNIFICANCE_TECHCERT_Est_Current, result.ProgressScore.ProgressSignificance.CurrentYear);
            Assert.Equal(establishmentPerformance.PROGRESS_SIGNIFICANCE_TECHCERT_Est_Previous, result.ProgressScore.ProgressSignificance.PreviousYear);
            Assert.Equal(establishmentPerformance.PROGRESS_SIGNIFICANCE_TECHCERT_Est_Previous2, result.ProgressScore.ProgressSignificance.TwoYearsAgo);
            Assert.Equal(establishmentPerformance.UCI_INS_TECHCERT_Est_Current_Num_Coded, result.ProgressScore.ConfidenceLevelUpper);
            Assert.Equal(establishmentPerformance.LCI_INS_TECHCERT_Est_Current_Num_Coded, result.ProgressScore.ConfidenceLevelLower);

            Assert.Equal(establishmentPerformance.TALLPUP_TECHCERT_Est_Current_Num_Coded, result.AverageResult.NumberOfStudents.CurrentYear);
            Assert.Equal(establishmentPerformance.TALLPUP_TECHCERT_Est_Previous_Num_Coded, result.AverageResult.NumberOfStudents.PreviousYear);
            Assert.Equal(establishmentPerformance.TALLPUP_TECHCERT_Est_Previous2_Num_Coded, result.AverageResult.NumberOfStudents.TwoYearsAgo);

            Assert.Equal(establishmentPerformance.TALLPPE_TECHCERT_Est_Current_Num_Coded, result.AverageResult.Establishment.CurrentYear.Points);
            Assert.Equal(establishmentPerformance.TALLPPE_TECHCERT_Est_Previous_Num_Coded, result.AverageResult.Establishment.PreviousYear!.Points);
            Assert.Equal(establishmentPerformance.TALLPPE_TECHCERT_Est_Previous2_Num_Coded, result.AverageResult.Establishment.TwoYearsAgo!.Points);

            Assert.Equal(establishmentPerformance.TALLPPEGRD_TECHCERT_Est_Current, result.AverageResult.Establishment.CurrentYear.Grade);
            Assert.Equal(establishmentPerformance.TALLPPEGRD_TECHCERT_Est_Previous, result.AverageResult.Establishment.PreviousYear!.Grade);
            Assert.Equal(establishmentPerformance.TALLPPEGRD_TECHCERT_Est_Previous2, result.AverageResult.Establishment.TwoYearsAgo.Grade);

            Assert.Equal(englandPerformance.VA_INS_TECHCERT_Eng_Current_Num_Coded, result.ProgressScore.EnglandAverageScore);
            
            Assert.Equal(englandPerformance.TALLPPE_TECHCERT_Eng_Current_Num_Coded, result.AverageResult.England.CurrentYear.Points);
            Assert.Equal(englandPerformance.TALLPPE_TECHCERT_Eng_Previous_Num_Coded, result.AverageResult.England.PreviousYear!.Points);
            Assert.Equal(englandPerformance.TALLPPE_TECHCERT_Eng_Previous2_Num_Coded, result.AverageResult.England.TwoYearsAgo!.Points);

            Assert.Equal(englandPerformance.TALLPPEGRD_TECHCERT_Eng_Current, result.AverageResult.England.CurrentYear.Grade);
            Assert.Equal(englandPerformance.TALLPPEGRD_TECHCERT_Eng_Previous, result.AverageResult.England.PreviousYear!.Grade);
            Assert.Equal(englandPerformance.TALLPPEGRD_TECHCERT_Eng_Previous2, result.AverageResult.England.TwoYearsAgo!.Grade);
            Assert.Equal(new CodedDouble[] { englandPerformance.ProgBand_Techcert_Band1_Eng_Current_Pct_Coded, englandPerformance.ProgBand_Techcert_Band2_Eng_Current_Pct_Coded, englandPerformance.ProgBand_Techcert_Band3_Eng_Current_Pct_Coded, englandPerformance.ProgBand_Techcert_Band4_Eng_Current_Pct_Coded, englandPerformance.ProgBand_Techcert_Band5_Eng_Current_Pct_Coded }, result.ProgressScore.ProgressBandingPercentages);


            Assert.Equal(laPerformance.TALLPPE_TECHCERT_LA_Current_Num_Coded, result.AverageResult.LocalAuthority.CurrentYear.Points);
            Assert.Equal(laPerformance.TALLPPE_TECHCERT_LA_Previous_Num_Coded, result.AverageResult.LocalAuthority.PreviousYear!.Points);
            Assert.Equal(laPerformance.TALLPPE_TECHCERT_LA_Previous2_Num_Coded, result.AverageResult.LocalAuthority.TwoYearsAgo!.Points);

            Assert.Equal(laPerformance.TALLPPEGRD_TECHCERT_LA_Current, result.AverageResult.LocalAuthority.CurrentYear.Grade);
            Assert.Equal(laPerformance.TALLPPEGRD_TECHCERT_LA_Previous, result.AverageResult.LocalAuthority.PreviousYear!.Grade);
            Assert.Equal(laPerformance.TALLPPEGRD_TECHCERT_LA_Previous2, result.AverageResult.LocalAuthority.TwoYearsAgo!.Grade);

            // Disadvantaged students - Establishment
            Assert.Equal(establishmentPerformance.TALLPUP_TECHCERT_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.NumberOfStudents);
            Assert.Equal(establishmentPerformance.VA_INS_TECHCERT_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ProgressScore);
            Assert.Equal(establishmentPerformance.UCI_INS_TECHCERT_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelUpper);
            Assert.Equal(establishmentPerformance.LCI_INS_TECHCERT_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.ConfidenceLevelLower);
            Assert.Equal(establishmentPerformance.TALLPPE_TECHCERT_DIS_Est_Current_Num_Coded, result.DisadvantagedStudentsData.Establishment!.Result.Points);
            Assert.Equal(establishmentPerformance.TALLPPEGRD_TECHCERT_DIS_Est_Current, result.DisadvantagedStudentsData.Establishment!.Result.Grade);

            // Disadvantaged students - LocalAuthority
            Assert.Equal(laPerformance.TALLPUP_TECHCERT_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(laPerformance.VA_INS_TECHCERT_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ProgressScore);
            Assert.Equal(laPerformance.UCI_INS_TECHCERT_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper);
            Assert.Equal(laPerformance.LCI_INS_TECHCERT_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower);
            Assert.Equal(laPerformance.TALLPPE_TECHCERT_DIS_LA_Current_Num_Coded, result.DisadvantagedStudentsData.LocalAuthority.Result.Points);
            Assert.Equal(laPerformance.TALLPPEGRD_TECHCERT_DIS_LA_Current, result.DisadvantagedStudentsData.LocalAuthority.Result.Grade);

            // Disadvantaged students - England
            Assert.Equal(englandPerformance.TALLPUP_TECHCERT_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(englandPerformance.VA_INS_TECHCERT_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ProgressScore);
            Assert.Equal(englandPerformance.UCI_INS_TECHCERT_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ConfidenceLevelUpper);
            Assert.Equal(englandPerformance.LCI_INS_TECHCERT_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.ConfidenceLevelLower);
            Assert.Equal(englandPerformance.TALLPPE_TECHCERT_DIS_Eng_Current_Num_Coded, result.DisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(englandPerformance.TALLPPEGRD_TECHCERT_DIS_Eng_Current, result.DisadvantagedStudentsData.England.Result.Grade);

            // NonDisadvantaged students - LocalAuthority
            Assert.Equal(laPerformance.TALLPUP_TECHCERT_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.NumberOfStudents);
            Assert.Equal(laPerformance.VA_INS_TECHCERT_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ProgressScore);
            Assert.Equal(laPerformance.UCI_INS_TECHCERT_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelUpper);
            Assert.Equal(laPerformance.LCI_INS_TECHCERT_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.ConfidenceLevelLower);
            Assert.Equal(laPerformance.TALLPPE_TECHCERT_NOTDIS_LA_Current_Num_Coded, result.NonDisadvantagedStudentsData.LocalAuthority.Result.Points);
            Assert.Equal(laPerformance.TALLPPEGRD_TECHCERT_NOTDIS_LA_Current, result.NonDisadvantagedStudentsData.LocalAuthority.Result.Grade);

            // NonDisadvantaged students - England
            Assert.Equal(englandPerformance.TALLPUP_TECHCERT_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.NumberOfStudents);
            Assert.Equal(englandPerformance.VA_INS_TECHCERT_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ProgressScore);
            Assert.Equal(englandPerformance.UCI_INS_TECHCERT_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ConfidenceLevelUpper);
            Assert.Equal(englandPerformance.LCI_INS_TECHCERT_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.ConfidenceLevelLower);
            Assert.Equal(englandPerformance.TALLPPE_TECHCERT_NOTDIS_Eng_Current_Num_Coded, result.NonDisadvantagedStudentsData.England.Result.Points);
            Assert.Equal(englandPerformance.TALLPPEGRD_TECHCERT_NOTDIS_Eng_Current, result.NonDisadvantagedStudentsData.England.Result.Grade);

            // Retention measures
            Assert.Equal(establishmentPerformance.T_INSCOPE_TECHCERT_RET_Est_Current_Num_Coded, result.RetainedAndAssessedData.NumberOfStudents.CurrentYear);
            Assert.Equal(establishmentPerformance.PT_RET_ASSESSED_TECHCERT_Est_Current_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.CurrentYear);
            Assert.Equal(establishmentPerformance.PT_RET_ASSESSED_TECHCERT_Est_Previous_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.PreviousYear);
            Assert.Equal(establishmentPerformance.PT_RET_ASSESSED_TECHCERT_Est_Previous2_Pct_Coded, result.RetainedAndAssessedData.EstablishmentAll.TwoYearsAgo);

            Assert.Equal(laPerformance.PT_RET_ASSESSED_TECHCERT_LA_Current_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.CurrentYear);
            Assert.Equal(laPerformance.PT_RET_ASSESSED_TECHCERT_LA_Previous_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.PreviousYear);
            Assert.Equal(laPerformance.PT_RET_ASSESSED_TECHCERT_LA_Previous2_Pct_Coded, result.RetainedAndAssessedData.LocalAuthorityAll.TwoYearsAgo);

            Assert.Equal(englandPerformance.PT_RET_ASSESSED_TECHCERT_Eng_Current_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.CurrentYear);
            Assert.Equal(englandPerformance.PT_RET_ASSESSED_TECHCERT_Eng_Previous_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.PreviousYear);
            Assert.Equal(englandPerformance.PT_RET_ASSESSED_TECHCERT_Eng_Previous2_Pct_Coded, result.RetainedAndAssessedData.EnglandAll.TwoYearsAgo);
        }
    }
}
