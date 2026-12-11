using Microsoft.FeatureManagement;
using Moq;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.Interfaces.Services.Performance;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Core.Tests.TestBuilders;
using SAPPub.Core.ValueObjects;
using SAPPub.Web.Tests.Unit.Page.Infrastructure;

namespace SAPPub.Web.Tests.Unit.Page.Areas.Profiles.KS2;

[Collection("WebAppCollection")]
public class NonMobilePupilsPageTests : PageTestsBase
{
    private const string Route = "/primary-performance/pupil-progress/non-mobile-pupils";
    private const string Urn = "143034";
    private const string SchoolName = "St Paul's Church of England Academy";
    private readonly Mock<IKS2PupilProgressService> _mockProgressService;

    public NonMobilePupilsPageTests(WebAppFixture fixture) : base(fixture)
    {
        _mockProgressService = UseMock<IKS2PupilProgressService>();

        var establishment = new EstablishmentMinimumTestBuilder()
            .WithURN(Urn)
            .WithEstablishmentName(SchoolName)
            .WithIsKeyStage2(true)
            .WithIsKeyStage4(false)
            .BuildServiceModel();

        UseMock<IEstablishmentService>()
            .Setup(service => service.GetEstablishmentMinimumAsync(Urn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(establishment);

        var featureManagerMock = UseMock<IFeatureManager>();
        featureManagerMock
            .Setup(feature => feature.IsEnabledAsync(It.IsAny<string>()))
            .ReturnsAsync(true);
    }

    [Fact]
    public async Task Page_Displays_AcademicYear_Introduction_And_NonMobileDefinition()
    {
        SetupProgress(new KS2PupilPerformanceBandings { Urn = Urn });

        var doc = await Fixture.BrowseToPage(BuildUrl(Urn, SchoolName, Route));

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
            Urn = Urn,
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

        var doc = await Fixture.BrowseToPage(BuildUrl(Urn, SchoolName, Route));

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
            Assert.Equal(SchoolName, doc.GetTableHeaderContentByIdAndIndex(tableId, 1, 0));
            Assert.Equal(scores[0], doc.GetTableCellContentByIdAndIndex(tableId, 1, 0));
            Assert.NotEmpty(doc.GetTableHeaderContentByIdAndIndex(tableId, 2, 0)!);
            Assert.Equal(scores[1], doc.GetTableCellContentByIdAndIndex(tableId, 2, 0));
            Assert.Equal("England average", doc.GetTableHeaderContentByIdAndIndex(tableId, 3, 0));
            Assert.Equal(scores[2], doc.GetTableCellContentByIdAndIndex(tableId, 3, 0));
        }

        _mockProgressService.Verify(service => service.GetNonMobilePupilProgressAsync(Urn, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Page_Renders_Ks2MiddleSchoolProgressCaveat()
    {
        SetupProgress(new KS2PupilPerformanceBandings { Urn = Urn });

        var doc = await Fixture.BrowseToPage(BuildUrl(Urn, SchoolName, Route));

        var details = doc.QuerySelector($"#ks2-pupil-progress-caveat-inset-text")!;

        Assert.Contains("We know from published performance data that pupils at middle schools, on average, have lower progress scores at the end of key stage 2 than pupils at primary schools. Also, due to the age range of pupils at middle schools, pupils will have only attended a middle school for a short time before they take their key stage 2 tests and will still have a number of years left at the school. This should be taken into account when comparing their results to schools which start educating their pupils from the beginning of key stage 1.", details.TextContent);
    }

    private void SetupProgress(KS2PupilPerformanceBandings performance) =>
        _mockProgressService
            .Setup(service => service.GetNonMobilePupilProgressAsync(Urn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(performance);

    private static CodedDouble Score(double value) => new(value, string.Empty, value.ToString());
}
