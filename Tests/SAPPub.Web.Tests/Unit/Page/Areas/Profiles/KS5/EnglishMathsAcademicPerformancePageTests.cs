using Moq;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.Interfaces.Services.Performance;
using SAPPub.Core.ServiceModels;
using SAPPub.Core.ServiceModels.Common;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Core.Tests.TestBuilders;
using SAPPub.Core.ValueObjects;
using SAPPub.Web.Constants;
using SAPPub.Web.Tests.Unit.Page.Infrastructure;

namespace SAPPub.Web.Tests.Unit.Page.Areas.Profiles;

[Collection("WebAppCollection")]
public class EnglishMathsAcademicPerformancePageTests : PageTestsBase
{
    private string _pageRoute = "/16-to-19-performance/english-and-maths";
    private string _urn = "100279";
    private string _laName = "Test LA";
    private readonly EstablishmentServiceModel _establishment = new();
    private readonly EnglishMathsQualificationModel _englishMathsQualificationModel;
    private readonly Mock<IEnglishAndMathsQualificationsService> _englishAndMathsQualificationsService = new();
    private readonly Mock<IEstablishmentService> _mockEstablishmentService;

    private EstablishmentMinimumServiceModel fakeMinimumEstablishment;


    public EnglishMathsAcademicPerformancePageTests(WebAppFixture fixture) : base(fixture)
    {
        _englishAndMathsQualificationsService = UseMock<IEnglishAndMathsQualificationsService>();
        _mockEstablishmentService = UseMock<IEstablishmentService>();
        _establishment = new EstablishmentTestBuilder()
            .WithURN(_urn)
            .WithEstablishmentName($"School{_urn}")
            .WithIsKeyStage5(true)
            .WithSixthForm(true)
            .WithLAName(_laName)
            .BuildServiceModel();

        fakeMinimumEstablishment = new EstablishmentMinimumTestBuilder()
            .WithIsKeyStage2(true)
            .WithLAName("Sheffield")
            .WithIsKeyStage4(true)
            .WithIsKeyStage5(true)
            .WithWebsite("https://www.gov.uk/")
            .BuildServiceModel();

        _mockEstablishmentService
            .Setup(a => a.GetEstablishmentMinimumAsync(It.IsAny<string>(), CancellationToken.None))
            .ReturnsAsync(fakeMinimumEstablishment);

        _englishMathsQualificationModel = GetEnglishMathsQualificationModel();

        _mockEstablishmentService
           .Setup(a => a.GetEstablishmentAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
           .ReturnsAsync(_establishment);

        _englishAndMathsQualificationsService
            .Setup(s => s.GetEnglishAndMathsQualificationDetailsAsync(_urn, It.IsAny<CancellationToken>()))
            .ReturnsAsync(_englishMathsQualificationModel);
    }

    [Fact]
    public async Task EnglishMathsQualifications_HasCorrectTitle()
    {
        // Arrange
        var url = BuildUrl(_establishment.URN, _establishment.EstablishmentName, _pageRoute);

        // Act
        var doc = await Fixture.BrowseToPage(url);

        // Assert
        var title = doc.QuerySelector("title");
        Assert.NotNull(title);

        var expectedTitle = $"School100279 - 16 to 19 - English and maths - Find and compare school and college profiles - GOV.UK";
        Assert.Contains(expectedTitle, title.TextContent.Trim());
    }

    [Fact]
    public async Task EnglishMathsQualifications_DisplaysHeading()
    {
        var url = BuildUrl(_establishment.URN, _establishment.EstablishmentName, _pageRoute);

        // Act
        var doc = await Fixture.BrowseToPage(url);

        // Assert
        var heading = doc.QuerySelectorAll("h2");
        Assert.NotNull(heading[2]);
        Assert.Contains("English and maths", heading[2].TextContent.Trim());
    }

    [Fact]
    public async Task EnglishMathsQualifications_Displays_VerticalNavigation()
    {
        var url = BuildUrl(_establishment.URN, _establishment.EstablishmentName, _pageRoute);

        // Act
        var doc = await Fixture.BrowseToPage(url);

        // Assert
        Assert.NotNull(doc.QuerySelector(".moj-side-navigation"));
        Assert.Equal(5, doc.QuerySelectorAll(".moj-side-navigation__item").Length);
        Assert.Single(doc.QuerySelectorAll(".moj-side-navigation__item--active"));
    }

    [Fact]
    public async Task EnglishMathsQualifications_Has_Correct_Sub_Navigation_Links()
    {
        // Arrange
        var url = BuildUrl(_establishment.URN, _establishment.EstablishmentName, _pageRoute);

        // Act
        var doc = await Fixture.BrowseToPage(url);
        var container = doc.QuerySelector("#sub-navigation-academic-performance");
        var links = container?.QuerySelectorAll(".moj-sub-navigation__link");

        Assert.NotNull(links);
        Assert.Equal(4, links.Length);
    }

    [Fact]
    public async Task EnglishMathsQualifications_DisplaysTechnicalGuidanceLink()
    {
        var url = BuildUrl(_establishment.URN, _establishment.EstablishmentName, _pageRoute);

        // Act
        var doc = await Fixture.BrowseToPage(url);

        // Assert
        var techGuidanceLink = doc.QuerySelector("#tech-guidance-link");
        Assert.NotNull(techGuidanceLink);
        Assert.Contains("https://www.gov.uk/government/publications/16-to-19-accountability-headline-measures-technical-guide", techGuidanceLink.GetAttribute("href"));
        Assert.Contains("16 to 19 accountability technical guide", techGuidanceLink.InnerHtml.Trim());
    }    

    [Fact]
    public async Task English_Qualifications_Displays_ProgressScore()
    {
        var url = BuildUrl(_establishment.URN, _establishment.EstablishmentName, _pageRoute);

        // Act
        var doc = await Fixture.BrowseToPage(url);

        // Assert - page headings are H3
        var h3Elements = doc.GetElementsByTagName("h3");
        Assert.Contains(h3Elements, x => x.TextContent.Trim() == "English");

        var expectedModel = GetEnglishMathsQualificationModel();

        // Assert no of students completed qualification
        var noOfStudentsInfo = doc.QuerySelector("#no-of-students-included-for-english-info");
        Assert.NotNull(noOfStudentsInfo);
        Assert.Equal($"Number of students included for English: {expectedModel.AverageEnglishProgress.NumberOfStudents.Value.ToString()}", noOfStudentsInfo.TextContent.Trim());

        // Assert table contents
        Assert.Contains("Comparison group", doc.GetTableHeaderContentByIdAndIndex("english-scores-and-progres", 0, 0));
        Assert.Contains("Progress score", doc.GetTableHeaderContentByIdAndIndex("english-scores-and-progres", 0, 1));
        Assert.Contains("Students entered", doc.GetTableHeaderContentByIdAndIndex("english-scores-and-progres", 0, 2));

        Assert.Equal("School or college", doc.GetTableHeaderContentByIdAndIndex("english-scores-and-progres", 1, 0));
        Assert.Equal(expectedModel.AverageEnglishProgress.SchoolOrCollege.Value.ToString(), doc.GetTableCellContentByIdAndIndex("english-scores-and-progres", 1, 0));
        Assert.Equal(expectedModel.EnteredForEnglishQualification.SchoolOrCollege.Value.ToString() + "%", doc.GetTableCellContentByIdAndIndex("english-scores-and-progres", 1, 1));

        Assert.Equal($"{_laName} average", doc.GetTableHeaderContentByIdAndIndex("english-scores-and-progres", 2, 0));
        Assert.Equal(expectedModel.AverageEnglishProgress.LaAverage.Value.ToString(), doc.GetTableCellContentByIdAndIndex("english-scores-and-progres", 2, 0));
        Assert.Equal(expectedModel.EnteredForEnglishQualification.LaAverage.Value.ToString() + "%", doc.GetTableCellContentByIdAndIndex("english-scores-and-progres", 2, 1));

        Assert.Equal("England average", doc.GetTableHeaderContentByIdAndIndex("english-scores-and-progres", 3, 0));
        Assert.Equal(expectedModel.AverageEnglishProgress.EnglandAverage.Value.ToString(), doc.GetTableCellContentByIdAndIndex("english-scores-and-progres", 3, 0));
        Assert.Equal(expectedModel.EnteredForEnglishQualification.EnglandAverage.Value.ToString() + "%", doc.GetTableCellContentByIdAndIndex("english-scores-and-progres", 3, 1));
    }

    [Fact]
    public async Task Maths_Qualifications_Displays_ProgressScore()
    {
        var url = BuildUrl(_establishment.URN, _establishment.EstablishmentName, _pageRoute);

        // Act
        var doc = await Fixture.BrowseToPage(url);

        // Assert - page headings are H3
        var h3Elements = doc.GetElementsByTagName("h3");
        Assert.Contains(h3Elements, x => x.TextContent.Trim() == "Maths");

        var expectedModel = GetEnglishMathsQualificationModel();

        // Assert no of students completed qualification
        var noOfStudentsInfo = doc.QuerySelector("#no-of-students-included-for-maths-info");
        Assert.NotNull(noOfStudentsInfo);
        Assert.Equal($"Number of students included for maths: {expectedModel.AverageMathsProgress.NumberOfStudents.Value.ToString()}", noOfStudentsInfo.TextContent.Trim());

        // Assert table contents
        Assert.Contains("Comparison group", doc.GetTableHeaderContentByIdAndIndex("maths-scores-and-progres", 0, 0));
        Assert.Contains("Progress score", doc.GetTableHeaderContentByIdAndIndex("maths-scores-and-progres", 0, 1));
        Assert.Contains("Students entered", doc.GetTableHeaderContentByIdAndIndex("maths-scores-and-progres", 0, 2));

        Assert.Equal("School or college", doc.GetTableHeaderContentByIdAndIndex("maths-scores-and-progres", 1, 0));
        Assert.Equal(expectedModel.AverageMathsProgress.SchoolOrCollege.Value.ToString(), doc.GetTableCellContentByIdAndIndex("maths-scores-and-progres", 1, 0));
        Assert.Equal(expectedModel.EnteredForMathsQualification.SchoolOrCollege.Value.ToString() + "%", doc.GetTableCellContentByIdAndIndex("maths-scores-and-progres", 1, 1));

        Assert.Equal($"{_laName} average", doc.GetTableHeaderContentByIdAndIndex("maths-scores-and-progres", 2, 0));
        Assert.Equal(expectedModel.AverageMathsProgress.LaAverage.Value.ToString(), doc.GetTableCellContentByIdAndIndex("maths-scores-and-progres", 2, 0));
        Assert.Equal(expectedModel.EnteredForMathsQualification.LaAverage.Value.ToString() + "%", doc.GetTableCellContentByIdAndIndex("maths-scores-and-progres", 2, 1));

        Assert.Equal("England average", doc.GetTableHeaderContentByIdAndIndex("maths-scores-and-progres", 3, 0));
        Assert.Equal(expectedModel.AverageMathsProgress.EnglandAverage!.Value.ToString(), doc.GetTableCellContentByIdAndIndex("maths-scores-and-progres", 3, 0));
        Assert.Equal(expectedModel.EnteredForMathsQualification.EnglandAverage.Value.ToString() + "%", doc.GetTableCellContentByIdAndIndex("maths-scores-and-progres", 3, 1));
    }

    [Fact]
    public async Task EnglishMathsQualificationsPage_DisplaysBottomPagination_WithCorrectDestinations()
    {
        // Arrange
        var url = BuildUrl(_establishment.URN, _establishment.EstablishmentName, _pageRoute);

        // Act
        var doc = await Fixture.BrowseToPage(url);

        // Assert
        var pagination = doc.QuerySelector("nav.govuk-pagination");
        Assert.NotNull(pagination);

        var previousLink = pagination.QuerySelector(".govuk-pagination__prev a");
        var nextLink = pagination.QuerySelector(".govuk-pagination__next a");

        Assert.NotNull(previousLink);
        Assert.Contains("/16-to-19-performance/level-2-qualifications", previousLink.GetAttribute("href"));

        Assert.NotNull(nextLink);
        Assert.Contains("/16-to-19-performance/subjects-entered", nextLink.GetAttribute("href"));
    }

    private EnglishMathsQualificationModel GetEnglishMathsQualificationModel()
    {
        return new EnglishMathsQualificationModel
        {
            Urn = _establishment.URN,
            SchoolName = _establishment.EstablishmentName,
            IsKS2 = false,
            IsKS4 = false,
            IsKS5 = true,
            LAName = "Test LA",
            AverageEnglishProgress = new EnglishMathsScoreModel
            {
                NumberOfStudents = new CodedDouble(1, string.Empty, "1"),
                SchoolOrCollege = new CodedDouble(2, string.Empty, "2"),
                LaAverage = new CodedDouble(3, string.Empty, "3"),
                EnglandAverage = new CodedDouble(4, string.Empty, "4")
            },
            AverageMathsProgress = new EnglishMathsScoreModel
            {
                NumberOfStudents = new CodedDouble(5, string.Empty, "5"),
                SchoolOrCollege = new CodedDouble(6, string.Empty, "6"),
                LaAverage = new CodedDouble(7, string.Empty, "7"),
                EnglandAverage = new CodedDouble(8, string.Empty, "8")
            },
            EnteredForEnglishQualification = new EnglishMathsScoreModel
            {
                NumberOfStudents = CodedDouble.Empty,
                SchoolOrCollege = new CodedDouble(10, string.Empty, "10"),
                LaAverage = new CodedDouble(11, string.Empty, "11"),
                EnglandAverage = new CodedDouble(12, string.Empty, "12")
            },
            EnteredForMathsQualification = new EnglishMathsScoreModel
            {
                NumberOfStudents = CodedDouble.Empty,
                SchoolOrCollege = new CodedDouble(14, string.Empty, "14"),
                LaAverage = new CodedDouble(15, string.Empty, "15"),
                EnglandAverage = new CodedDouble(16, string.Empty, "16")
            },
            NumberOfDisadvantagedStudentsEnglish = new SimpleCodedDoubleTableModel
            {
                SchoolOrCollege = new CodedDouble(17, "", "17"),
                LocalAuthority = new CodedDouble(18, "", "18"),
                England = new CodedDouble(19, "", "19")
            },
            NumberOfDisadvantagedStudentsMaths = new SimpleCodedDoubleTableModel
            {
                SchoolOrCollege = new CodedDouble(20, "", "20"),
                LocalAuthority = new CodedDouble(21, "", "21"),
                England = new CodedDouble(22, "", "22")
            },
            NumberOfNonDisadvantagedStudentsEnglish = new SimpleCodedDoubleTableModel
            {
                SchoolOrCollege = new CodedDouble(0, "", "0"),
                LocalAuthority = new CodedDouble(23, "", "23"),
                England = new CodedDouble(24, "", "24")
            },
            NumberOfNonDisadvantagedStudentsMaths = new SimpleCodedDoubleTableModel
            {
                SchoolOrCollege = new CodedDouble(0, "", "0"),
                LocalAuthority = new CodedDouble(25, "", "25"),
                England = new CodedDouble(26, "", "26")
            },
            ProgressOfDisadvantagedStudentsEnglish = new SimpleCodedDoubleTableModel
            {
                SchoolOrCollege = new CodedDouble(27, "", "27"),
                LocalAuthority = new CodedDouble(28, "", "28"),
                England = new CodedDouble(29, "", "29")
            },
            ProgressOfDisadvantagedStudentsMaths = new SimpleCodedDoubleTableModel
            {
                SchoolOrCollege = new CodedDouble(30, "", "30"),
                LocalAuthority = new CodedDouble(31, "", "31"),
                England = new CodedDouble(32, "", "32")
            },
            ProgressOfNonDisadvantagedStudentsEnglish = new SimpleCodedDoubleTableModel
            {
                SchoolOrCollege = new CodedDouble(0, "", "0"),
                LocalAuthority = new CodedDouble(33, "", "33"),
                England = new CodedDouble(34, "", "34")
            },
            ProgressOfNonDisadvantagedStudentsMaths = new SimpleCodedDoubleTableModel
            {
                SchoolOrCollege = new CodedDouble(0, "", "0"),
                LocalAuthority = new CodedDouble(35, "", "35"),
                England = new CodedDouble(36, "", "36")
            }
        };
    }
}
