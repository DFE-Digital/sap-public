using Microsoft.AspNetCore.Routing;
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
public class NonMobilePupilsPageTests : PageTestsBase
{
    private const string _route = "/primary-performance/pupil-progress/non-mobile-pupils";
    private const string _urn = "143034";
    private const string _schoolName = "St Paul's Church of England Academy";
    private readonly Mock<IKS2PupilProgressService> _mockProgressService;

    public NonMobilePupilsPageTests(WebAppFixture fixture) : base(fixture)
    {
        _mockProgressService = UseMock<IKS2PupilProgressService>();

        SetupEstablishment("2");

        var featureManagerMock = UseMock<IFeatureManager>();
        featureManagerMock
            .Setup(feature => feature.IsEnabledAsync(It.IsAny<string>()))
            .ReturnsAsync(true);
    }

    private void SetupEstablishment(string phaseOfEducation)
    {
        var establishment = new EstablishmentMinimumTestBuilder()
            .WithURN(_urn)
            .WithEstablishmentName(_schoolName)
            .WithIsKeyStage2(true)
            .WithIsKeyStage4(false)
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

    [Fact]
    public async Task Page_Displays_AcademicYear_Introduction_And_NonMobileDefinition()
    {
        SetupProgress(new KS2PupilPerformanceBandings { Urn = _urn });

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        var body = doc.QuerySelector("#guide-contents")!.TextContent;
        Assert.Contains("Information in this section is for the", body);
        Assert.Contains("academic year.", body);
        Assert.Contains(doc.GetElementsByTagName("h3"), heading => heading.TextContent.Trim() == "Progress made by non-mobile pupils");
        Assert.Contains("This shows the progress non-mobile pupils made at this school between year 2 (key stage 1) and year 6 (key stage 2).", body);
        Assert.Contains("These scores help show how well the school supports pupils in making progress during their time in primary school.", body);

        var scoreDetails = doc.QuerySelector("#details-progress-score");
        var groupDetails = doc.QuerySelector("#details-non-mobile-pupils-group");
        Assert.NotNull(scoreDetails);
        Assert.NotNull(groupDetails);
        Assert.Equal(2, doc.QuerySelectorAll("details.govuk-details").Length);
        Assert.False(scoreDetails.HasAttribute("open"));
        Assert.False(groupDetails.HasAttribute("open"));
        Assert.Equal("What we mean by non-mobile pupils", groupDetails.QuerySelector(".govuk-details__summary-text")!.TextContent.Trim());
        Assert.Contains("Non-mobile pupils are pupils who were at the school throughout both year 5 and year 6.", groupDetails.TextContent);
    }

    [Fact]
    public async Task Page_Displays_ProgressTables_WithSchoolLocalAuthorityAndEnglandScores()
    {
        SetupProgress(new KS2PupilPerformanceBandings
        {
            Urn = _urn,
            EstablishmentReadingScore = Score(1.1),
            EstablishmentWritingScore = Score(2.2),
            EstablishmentMathsScore = Score(3.3),
            LocalAuthorityReadingScore = Score(-1.1),
            LocalAuthorityWritingScore = Score(-2.2),
            LocalAuthorityMathsScore = Score(-3.3),
            EnglandAverageReadingScore = Score(0.4),
            EnglandAverageWritingScore = Score(0.5),
            EnglandAverageMathsScore = Score(0.6)
        });

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        var expectedScores = new Dictionary<string, string[]>
        {
            ["reading"] = ["1.1", "-1.1", "0.4"],
            ["writing"] = ["2.2", "-2.2", "0.5"],
            ["maths"] = ["3.3", "-3.3", "0.6"]
        };

        foreach (var (subject, scores) in expectedScores)
        {
            var tableId = $"{subject}-progress-table";
            Assert.Equal("Comparison group", doc.GetTableHeaderContentByIdAndIndex(tableId, 0, 0));
            Assert.Equal("Progress score", doc.GetTableHeaderContentByIdAndIndex(tableId, 0, 1));
            Assert.Equal(_schoolName, doc.GetTableHeaderContentByIdAndIndex(tableId, 1, 0));
            Assert.Equal(scores[0], doc.GetTableCellContentByIdAndIndex(tableId, 1, 0));
            Assert.NotEmpty(doc.GetTableHeaderContentByIdAndIndex(tableId, 2, 0)!);
            Assert.Equal(scores[1], doc.GetTableCellContentByIdAndIndex(tableId, 2, 0));
            Assert.Equal("England average", doc.GetTableHeaderContentByIdAndIndex(tableId, 3, 0));
            Assert.Equal(scores[2], doc.GetTableCellContentByIdAndIndex(tableId, 3, 0));
        }

        _mockProgressService.Verify(service => service.GetNonMobilePupilProgressAsync(_urn, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("6", "11")]
    [InlineData("6", "10")]
    [InlineData("6", "12")]
    public async Task Page_Renders_Ks2JuniorSchoolProgressCaveat_NotDisplayed(string ageRangeLow, string ageRangeHigh)
    {
        //setup
        SetupProgress(new KS2PupilPerformanceBandings { Urn = _urn });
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
        SetupProgress(new KS2PupilPerformanceBandings { Urn = _urn });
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
        SetupProgress(new KS2PupilPerformanceBandings { Urn = _urn });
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
        SetupProgress(new KS2PupilPerformanceBandings { Urn = _urn });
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
        SetupProgress(new KS2PupilPerformanceBandings { Urn = _urn });
        SetupEstablishment(phaseOfEducationId, ageRangeLow, ageRangeHigh);

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        var detailsJunior = doc.QuerySelector($"#ks2-junior-school-progress-caveat-inset-text")!;
        var detailsMiddle = doc.QuerySelector($"#ks2-middle-school-progress-caveat-inset-text")!;

        //assert
        Assert.NotNull(detailsJunior);
        Assert.Null(detailsMiddle);
    }

    private void SetupProgress(KS2PupilPerformanceBandings performance) =>
        _mockProgressService
            .Setup(service => service.GetNonMobilePupilProgressAsync(_urn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(performance);

    private static CodedDouble Score(double value) => new(value, string.Empty, value.ToString());
}
