using Microsoft.FeatureManagement;
using Moq;
using SAPPub.Core.Enums;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.Interfaces.Services.Performance;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Core.Tests.TestBuilders;
using SAPPub.Core.ValueObjects;
using SAPPub.Web.Tests.Unit.Page.Infrastructure;
using static SAPPub.Web.Constants.Constants;

namespace SAPPub.Web.Tests.Unit.Page.Areas.Profiles.KS2;

[Collection("WebAppCollection")]
public class AllPupilsProgressWorkingsPageTests : PageTestsBase
{
    private const string _route = "/primary-performance/pupil-progress/all-pupils";
    private readonly string _urn = "143034";
    private readonly string _schoolName = "St Paul's Church of England Academy";

    private static readonly string[] _subjects = ["reading", "writing", "maths"];
    private static readonly string[] _bandingNames = ["Well above average", "Above average", "Average", "Below average", "Well below average"];

    public AllPupilsProgressWorkingsPageTests(WebAppFixture fixture) : base(fixture)
    {
        SetupEstablishment("2");

        UseMock<IFeatureManager>()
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

    private static CodedDouble Coded(double value) => new(value, string.Empty, value.ToString());

    private static CodedString Banding => new("3", string.Empty, "3");

    private static (ProgressBanding? ProgressBanding, CodedDouble Percentage)[] BandingPercentages(double start) =>
    [
        (ProgressBanding.WellAboveAverage, Coded(start)),
        (ProgressBanding.AboveAverage, Coded(start + 1)),
        (ProgressBanding.Average, Coded(start + 2)),
        (ProgressBanding.BelowAverage, Coded(start + 3)),
        (ProgressBanding.WellBelowAverage, Coded(start + 4))
    ];

    private void SetupProgress(KS2PupilPerformanceBandings performance) =>
        UseMock<IKS2PupilProgressService>()
            .Setup(a => a.GetPupilProgressAsync(_urn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(performance);

    private static KS2PupilPerformanceBandings Performance(string urn) => new()
    {
        Urn = urn,
        EstablishmentReadingScore = Coded(1.1),
        EstablishmentWritingScore = Coded(2.2),
        EstablishmentMathsScore = Coded(3.3),
        EstablishmentReadingProgressBanding = Banding,
        EstablishmentWritingProgressBanding = Banding,
        EstablishmentMathsProgressBanding = Banding,
        EstablishmentEligiblePupilCount = Coded(30),
        EstablishmentReadingEligbilityPercent = Coded(85),
        EstablishmentWritingEligbilityPercent = Coded(61),
        EstablishmentMathsEligbilityPercent = Coded(52),
        ReadingProgressBandingPercentages = BandingPercentages(10),
        WritingProgressBandingPercentages = BandingPercentages(20),
        MathsProgressBandingPercentages = BandingPercentages(30)
    };

    [Fact]
    public async Task Page_Displays_EligiblePupilsAndCoveragePercentage_ForEachSubject()
    {
        SetupProgress(Performance(_urn));

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        string[] expectedCoverage = ["85%", "61%", "52%"];
        for (var i = 0; i < _subjects.Length; i++)
        {
            var tableId = $"{_subjects[i]}-progress-workings-table";
            Assert.Equal(_schoolName, doc.GetTableCellContentByIdAndIndex(tableId, 1, 0));
            Assert.Equal("30", doc.GetTableCellContentByIdAndIndex(tableId, 1, 1));
            Assert.Equal(expectedCoverage[i], doc.GetTableCellContentByIdAndIndex(tableId, 1, 2));
        }
    }

    [Fact]
    public async Task Page_Displays_PerformanceLevelPercentages_ForEachSubject()
    {
        SetupProgress(Performance(_urn));

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        double[] starts = [10, 20, 30];
        for (var i = 0; i < _subjects.Length; i++)
        {
            var tableId = $"{_subjects[i]}-performance-levels-table";
            for (var band = 0; band < _bandingNames.Length; band++)
            {
                Assert.Contains(_bandingNames[band], doc.GetTableCellContentByIdAndIndex(tableId, band + 1, 0));
                Assert.Equal($"{starts[i] + band}%", doc.GetTableCellContentByIdAndIndex(tableId, band + 1, 1));
            }
        }
    }

    [Fact]
    public async Task Page_Displays_NotAvailable_WhenCoverageAndPercentagesMissing()
    {
        SetupProgress(new KS2PupilPerformanceBandings
        {
            Urn = _urn,
            EstablishmentReadingProgressBanding = Banding,
            EstablishmentWritingProgressBanding = Banding,
            EstablishmentMathsProgressBanding = Banding
        });

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        foreach (var subject in _subjects)
        {
            Assert.Equal("Not available", doc.GetTableCellContentByIdAndIndex($"{subject}-progress-workings-table", 1, 2));
            Assert.Equal("Not available", doc.GetTableCellContentByIdAndIndex($"{subject}-performance-levels-table", 1, 1));
        }
    }

    [Fact]
    public async Task Page_RendersCollapsedWorkingsDetails_WithSummaryAndGuidanceLink()
    {
        SetupProgress(Performance(_urn));

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        foreach (var subject in _subjects)
        {
            var details = doc.QuerySelector($"#details-{subject}-progress-workings")!;
            Assert.False(details.HasAttribute("open"));
            Assert.Contains("govuk-details", details.ClassName);
            Assert.Equal($"How this school's {subject} progress score was worked out", details.QuerySelector("summary")!.TextContent.Trim());
            Assert.Contains("primary accountability measures guidance", details.QuerySelector("a.govuk-link")!.TextContent);
        }
    }

    [Fact]
    public async Task Page_Renders_UniqueWorkingsDetailsIdPerSubject()
    {
        SetupProgress(Performance(_urn));

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        foreach (var subject in _subjects)
        {
            Assert.Single(doc.QuerySelectorAll($"#details-{subject}-progress-workings"));
        }
    }

    [Theory]
    [InlineData("6", "11")]
    [InlineData("6", "10")]
    [InlineData("6", "12")]
    public async Task Page_Renders_Ks2JuniorSchoolProgressCaveat_NotDisplayed(string ageRangeLow, string ageRangeHigh)
    {
        //setup
        SetupProgress(Performance(_urn));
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
        SetupProgress(Performance(_urn));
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
        SetupProgress(Performance(_urn));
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
        SetupProgress(Performance(_urn));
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
        SetupProgress(Performance(_urn));
        SetupEstablishment(phaseOfEducationId, ageRangeLow, ageRangeHigh);

        var doc = await Fixture.BrowseToPage(BuildUrl(_urn, _schoolName, _route));

        var detailsJunior = doc.QuerySelector($"#ks2-junior-school-progress-caveat-inset-text")!;
        var detailsMiddle = doc.QuerySelector($"#ks2-middle-school-progress-caveat-inset-text")!;

        //assert
        Assert.NotNull(detailsJunior);
        Assert.Null(detailsMiddle);
    }
}
