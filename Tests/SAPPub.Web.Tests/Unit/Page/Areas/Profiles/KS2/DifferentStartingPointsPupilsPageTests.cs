using Microsoft.FeatureManagement;
using Moq;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.Interfaces.Services.Performance;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Core.Tests.TestBuilders;
using SAPPub.Core.ValueObjects;
using SAPPub.Web.Tests.Unit.Page.Infrastructure;
using static SAPPub.Web.Constants.Constants;

namespace SAPPub.Web.Tests.Unit.Page.Areas.Profiles.KS2;

[Collection("WebAppCollection")]
public class DifferentStartingPointsPupilsPageTests : PageTestsBase
{
    private const string _route = "/primary-performance/pupil-progress/different-starting-points";
    private readonly string _urn = "143034";
    private readonly string _schoolName = "St Paul's Church of England Academy";
    private readonly Mock<IKS2PupilProgressService> _mockProgressService;

    private static readonly string[] Subjects = ["reading", "writing", "maths"];
    private static readonly string[] StartingPoints = ["Low attainment", "Middle attainment", "High attainment"];
    private static readonly string[] StartingPointIds = ["low", "mid", "high"];

    private KS2PriorAttainmentPupilProgress EmptyProgress() => new()
    {
        Urn = _urn,
        LowPriorAttainers = new KS2PupilPerformanceBandings { Urn = _urn },
        MidPriorAttainers = new KS2PupilPerformanceBandings { Urn = _urn },
        HighPriorAttainers = new KS2PupilPerformanceBandings { Urn = _urn }
    };


    public DifferentStartingPointsPupilsPageTests(WebAppFixture fixture) : base(fixture)
    {
        _mockProgressService = UseMock<IKS2PupilProgressService>();

        SetupEstablishment("2");

        var featureManagerMock = UseMock<IFeatureManager>();
        featureManagerMock
            .Setup(f => f.IsEnabledAsync(It.IsAny<string>()))
            .ReturnsAsync(true);
    }

    private void SetupEstablishment(string phaseOfEducation)
    {
        var establishment = new EstablishmentMinimumTestBuilder()
            .WithURN(_urn)
            .WithEstablishmentName(_schoolName)
            .WithIsKeyStage2(true)
            .WithIsKeyStage4(false)
            .WithLAName("Test LA")
            .WithPhaseOfEducation(phaseOfEducation)
            .WithAgeRangeLow("3")
            .WithAgeRangeHigh("11")
            .BuildServiceModel();

        UseMock<IEstablishmentService>()
            .Setup(a => a.GetEstablishmentMinimumAsync(_urn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(establishment);
    }

    private void SetupEstablishment(string ageRangeLow, string ageRangeHigh)
    {
        var establishment = new EstablishmentMinimumTestBuilder()
            .WithURN(_urn)
            .WithEstablishmentName(_schoolName)
            .WithIsKeyStage2(true)
            .WithIsKeyStage4(false)
            .WithLAName("Test LA")
            .WithPhaseOfEducation("2")
            .WithAgeRangeLow(ageRangeLow)
            .WithAgeRangeHigh(ageRangeHigh)
            .BuildServiceModel();

        UseMock<IEstablishmentService>()
            .Setup(a => a.GetEstablishmentMinimumAsync(_urn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(establishment);
    }

    private void SetupEstablishment(string phaseOfEducation, string ageRangeLow, string ageRangeHigh)
    {
        var establishment = new EstablishmentMinimumTestBuilder()
            .WithURN(_urn)
            .WithEstablishmentName(_schoolName)
            .WithIsKeyStage2(true)
            .WithIsKeyStage4(false)
            .WithLAName("Test LA")
            .WithPhaseOfEducation(phaseOfEducation)
            .WithAgeRangeLow(ageRangeLow)
            .WithAgeRangeHigh(ageRangeHigh)
            .BuildServiceModel();

        UseMock<IEstablishmentService>()
            .Setup(a => a.GetEstablishmentMinimumAsync(_urn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(establishment);
    }

    private void SetupProgress(KS2PriorAttainmentPupilProgress performance) =>
        _mockProgressService
            .Setup(a => a.GetAttainmentPupilProgressAsync(_urn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(performance);

    private static string Expected(double value) => value.ToString("N1");

    /// <summary>
    /// Note the numbering convention here allows us to identify LA vs England vs School scores in dynamic loops in the tests
    /// This allows to keep the tests compact.
    /// </summary>
    private KS2PupilPerformanceBandings GetGroupScores(int n) => new()
    {
        Urn = _urn,
        EstablishmentReadingScore = GetCodedDouble(n + 0.1),
        EstablishmentWritingScore = GetCodedDouble(n + 0.2),
        EstablishmentMathsScore = GetCodedDouble(n + 0.3),
        LocalAuthorityReadingScore = GetCodedDouble(-(n + 0.1)),
        LocalAuthorityWritingScore = GetCodedDouble(-(n + 0.2)),
        LocalAuthorityMathsScore = GetCodedDouble(-(n + 0.3)),
        EnglandAverageReadingScore = GetCodedDouble(n + 10.1),
        EnglandAverageWritingScore = GetCodedDouble(n + 10.2),
        EnglandAverageMathsScore = GetCodedDouble(n + 10.3)
    };

    [Fact]
    public async Task Page_Displays_AcademicYear_Heading_AndIntroduction()
    {
        // Arrange
        SetupProgress(EmptyProgress());

        // Act
        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        // Assert
        var body = doc.QuerySelector("#guide-contents")!.TextContent;
        Assert.Contains("Information in this section is for the", body);
        Assert.Contains("academic year.", body);
        Assert.Contains(doc.GetElementsByTagName("h3"), x => x.TextContent.Trim() == "Progress made by pupils with different starting points");
        Assert.Contains("grouped by how they performed at the end of year 2.", body);
    }

    [Fact]
    public async Task Page_Displays_GuidanceDetails_CollapsedWithIds()
    {
        SetupProgress(EmptyProgress());

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        var scoreDetails = doc.QuerySelector("#details-progress-score");
        var startingPointDetails = doc.QuerySelector("#details-different-starting-points");
        Assert.NotNull(scoreDetails);
        Assert.NotNull(startingPointDetails);
        Assert.False(scoreDetails.HasAttribute("open"));
        Assert.False(startingPointDetails.HasAttribute("open"));

        Assert.Equal("What the progress score means and how it's worked out", scoreDetails.QuerySelector(".govuk-details__summary-text")!.TextContent.Trim());
        Assert.Equal("What we mean by different starting points", startingPointDetails.QuerySelector(".govuk-details__summary-text")!.TextContent.Trim());
    }

    [Fact]
    public async Task Page_Displays_SchoolProgressTables_WithCorrectRowsPerSubject()
    {
        // Arrange
        SetupProgress(new KS2PriorAttainmentPupilProgress
        {
            Urn = _urn,
            LowPriorAttainers = GetGroupScores(1),
            MidPriorAttainers = GetGroupScores(2),
            HighPriorAttainers = GetGroupScores(3)
        });

        // Act
        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        // Assert
        for (var a = 0; a < Subjects.Length; a++)
        {
            var tableId = $"{Subjects[a]}-progress-table";
            var subjectPart = (a + 1) / 10.0;

            Assert.Equal("Starting point at year 2", doc.GetTableHeaderContentByIdAndIndex(tableId, 0, 0));
            Assert.Equal("Progress score", doc.GetTableHeaderContentByIdAndIndex(tableId, 0, 1));

            for (var b = 0; b < StartingPoints.Length; b++)
            {
                var n = b + 1;
                Assert.Equal(StartingPoints[b], doc.GetTableCellContentByIdAndIndex(tableId, n, 0));
                Assert.Equal(Expected(n + subjectPart), doc.GetTableCellContentByIdAndIndex(tableId, n, 1));
            }
        }
    }

    [Fact]
    public async Task Page_Displays_CollapsedComparisonDetails_WithLA_And_EnglandScores()
    {
        // Arrange
        SetupProgress(new KS2PriorAttainmentPupilProgress
        {
            Urn = _urn,
            LowPriorAttainers = GetGroupScores(1),
            MidPriorAttainers = GetGroupScores(2),
            HighPriorAttainers = GetGroupScores(3)
        });

        // Act
        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        // Assert
        for (var a = 0; a < Subjects.Length; a++)
        {
            var details = doc.QuerySelector($"#details-{Subjects[a]}-comparison");
            Assert.NotNull(details);
            Assert.False(details.HasAttribute("open"));
            Assert.Equal("Compare with local and national averages", details.QuerySelector(".govuk-details__summary-text")!.TextContent.Trim());
            
            var detailsText = details.QuerySelector(".govuk-details__text")!;
            var startingPointHeadings = detailsText.QuerySelectorAll("h5"); 
            Assert.Equal(StartingPoints.Length, startingPointHeadings.Length);

            var subjectPart = (a + 1) / 10.0;

            for (var b = 0; b < StartingPoints.Length; b++)
            {
                Assert.Equal(StartingPoints[b], startingPointHeadings[b].TextContent.Trim());
                var n = b + 1;
                var tableId = $"{Subjects[a]}-{StartingPointIds[b]}-comparison-table";
                Assert.NotNull(details.QuerySelector($"#{tableId}"));

                Assert.Equal("Comparison group", doc.GetTableHeaderContentByIdAndIndex(tableId, 0, 0));
                Assert.Equal("Progress score", doc.GetTableHeaderContentByIdAndIndex(tableId, 0, 1));
                Assert.Equal("Test LA average", doc.GetTableCellContentByIdAndIndex(tableId, 1, 0));
                Assert.Equal(Expected(-(n + subjectPart)), doc.GetTableCellContentByIdAndIndex(tableId, 1, 1));
                Assert.Equal("England average", doc.GetTableCellContentByIdAndIndex(tableId, 2, 0));
                Assert.Equal(Expected(n + 10 + subjectPart), doc.GetTableCellContentByIdAndIndex(tableId, 2, 1));
            }

        }
    }

    [Fact]
    public async Task Page_Displays_NotAvailable_WhenScoresMissing()
    {
        // Arrange
        SetupProgress(EmptyProgress());

        // Act
        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        // Assert
        foreach (var subject in Subjects)
        { 
            for(var row = 1; row <= StartingPoints.Length; row++)
            {
                Assert.Equal("Not available", doc.GetTableCellContentByIdAndIndex($"{subject}-progress-table", row, 1));
            }
        }

        foreach(var startingPoint in StartingPointIds)
        {
            foreach (var subject in Subjects)
            {
                Assert.Equal("Not available", doc.GetTableCellContentByIdAndIndex($"{subject}-{startingPoint}-comparison-table", 1, 1));
                Assert.Equal("Not available", doc.GetTableCellContentByIdAndIndex($"{subject}-{startingPoint}-comparison-table", 2, 1));
            }
        }
    }

    [Theory]
    [InlineData("6", "11")]
    [InlineData("6", "10")]
    [InlineData("6", "12")]
    public async Task Page_Renders_Ks2JuniorSchoolProgressCaveat_NotDisplayed(string ageRangeLow, string ageRangeHigh)
    {
        //setup
        SetupProgress(EmptyProgress());
        SetupEstablishment(ageRangeLow, ageRangeHigh);

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        var detailsJunior = doc.QuerySelector($"#ks2-junior-school-progress-caveat-inset-text")!;

        //assert
        Assert.Null(detailsJunior);
    }
    [Theory]
    [InlineData("7", "11")]
    [InlineData("9", "11")]
    public async Task Page_Renders_Ks2JuniorSchoolProgressCaveat_IsDisplayed(string ageRangeLow, string ageRangeHigh)
    {
        //setup
        SetupProgress(EmptyProgress());
        SetupEstablishment(ageRangeLow, ageRangeHigh);

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        var detailsJunior = doc.QuerySelector($"#ks2-junior-school-progress-caveat-inset-text")!;
        var detailsMiddle = doc.QuerySelector($"#ks2-middle-school-progress-caveat-inset-text")!;

        //assert
        Assert.NotNull(detailsJunior);
        Assert.Null(detailsMiddle);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("2")]
    [InlineData("4")]
    [InlineData("6")]
    [InlineData("7")]
    public async Task Page_Renders_Ks2MiddleSchoolProgressCaveat_NotDisplayed(string phaseOfEducationId)
    {
        //setup
        SetupProgress(EmptyProgress());
        SetupEstablishment(phaseOfEducationId);

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        var detailsMiddle = doc.QuerySelector($"#ks2-middle-school-progress-caveat-inset-text")!;

        //assert
        Assert.Null(detailsMiddle);
    }
    [Theory]
    [InlineData("3")]
    [InlineData("5")]
    public async Task Page_Renders_Ks2MiddleSchoolProgressCaveat_IsDisplayed(string phaseOfEducationId)
    {
        //setup
        SetupProgress(EmptyProgress());
        SetupEstablishment(phaseOfEducationId);

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        var detailsJunior = doc.QuerySelector($"#ks2-junior-school-progress-caveat-inset-text")!;
        var detailsMiddle = doc.QuerySelector($"#ks2-middle-school-progress-caveat-inset-text")!;

        //assert
        Assert.Null(detailsJunior);
        Assert.NotNull(detailsMiddle);
    }

    [Theory]
    [InlineData("5", "9", "11")]
    public async Task Page_Both_Renders_Ks2JuniorSchoolProgressCaveat_IsDisplayed(string phaseOfEducationId, string ageRangeLow, string ageRangeHigh)
    {
        //setup
        SetupProgress(EmptyProgress());
        SetupEstablishment(phaseOfEducationId, ageRangeLow, ageRangeHigh);

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        var detailsJunior = doc.QuerySelector($"#ks2-junior-school-progress-caveat-inset-text")!;
        var detailsMiddle = doc.QuerySelector($"#ks2-middle-school-progress-caveat-inset-text")!;

        //assert
        Assert.NotNull(detailsJunior);
        Assert.Null(detailsMiddle);
    }

    private static CodedDouble GetCodedDouble(double value) => new(value, string.Empty, value.ToString());
}