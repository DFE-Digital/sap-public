using AngleSharp;
using Microsoft.FeatureManagement;
using Moq;
using SAPPub.Core.Enums;
using SAPPub.Core.Extensions;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.Interfaces.Services.Overview;
using SAPPub.Core.ServiceModels;
using SAPPub.Core.ServiceModels.Overview;
using SAPPub.Web.Tests.Unit.Page.Infrastructure;

namespace SAPPub.Web.Tests.Unit.Page.Areas.Profiles;

// Share the WebAppFixture across tests in this class so that we only start the web app once for all tests in this collection
// and run tests sequentially to avoid issues with shared state in the mock accessor.`
// The Mock accessor is cleared after each test, but if tests run in parallel, they could interfere with each other.

//closed - "123775" "Abbas and Templecombe Church of England Primary School"
//reopened - "150031" "Abbas and Templecombe Church School"
[Collection("WebAppCollection")]
public class OverviewPageTests : PageTestsBase
{
    private static string _pageRoute = "/overview";
    private readonly Mock<IOverviewService> _overview;
    private readonly Mock<IMySchoolsListService> _comparisonService;

    public OverviewPageTests(WebAppFixture fixture) : base(fixture)
    {
        // access the mocks needed by the controller endpoint being used
        _overview = UseMock<IOverviewService>();
        _comparisonService = UseMock<IMySchoolsListService>();

        _comparisonService
            .Setup(service => service.GetSavedEstablishments())
            .Returns(new List<string>());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task OverviewPage_ClosedSchool_ShowsSchoolClosedInfo(bool isClosed)
    {
        // Arrange


        var links = new List<EstablishmentLinkModel>()
        {
            new EstablishmentLinkModel()
            {
                Urn = "150031",
                Name = "Abbas and Templecombe Church School"
            }
        };

        var overviewModel = new OverviewModel()
        {
            Urn = "123775",
            SchoolName = "Abbas and Templecombe Church of England Primary School",
            ClosedDate = isClosed ? DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)) : null,
            Status = isClosed ? EstablishmentStatus.Closed : EstablishmentStatus.Open,
            Successors = links
        };
        _overview
            .Setup(service => service.GetOverviewAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(overviewModel);

        // Act
        var doc = await Fixture.BrowseToPage(BuildUrl(overviewModel.Urn, overviewModel.SchoolName, _pageRoute));

        // Assert
        //Assert.Contains(overviewModel.SchoolName, doc.GetRowContentByIdAndKey("school-closed-custom-card", "data-testid"));
        if (isClosed)
        {
            Assert.NotNull(doc.QuerySelector("[data-testid='school-closed-custom-card']"));
        }
        else
        {
            Assert.Null(doc.QuerySelector("[data-testid='school-closed-custom-card']"));
        }
    }

    [Fact]
    public async Task OverviewPage_SchoolOpenedInLast3YearsAndHasPredecessors_ShowsSchoolPredecessorInfo()
    {
        // Arrange
        var overviewModel = new OverviewModel()
        {
            Urn = "123775",
            SchoolName = "Abbas and Templecombe Church School",
            Status = EstablishmentStatus.Open,
            OpenDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-440)),
            Predecessors = new List<EstablishmentLinkModel>()
            {
                new EstablishmentLinkModel()
                {
                    Urn = "130051",
                    Name = "Abbas and Templecombe Church of England Primary School"
                },
                new EstablishmentLinkModel()
                {
                    Urn = "123457",
                    Name = "Predecessor School 2"
                }
            }
        };
        _overview
            .Setup(service => service.GetOverviewAsync(
                overviewModel.Urn,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(overviewModel);

        // Act
        var doc = await Fixture.BrowseToPage(BuildUrl(overviewModel.Urn, overviewModel.SchoolName, _pageRoute));

        // Assert
//        Assert.Contains(overviewModel.SchoolName, doc.GetRowContentByIdAndKey("school-details-summary", "Name"));
        var predecessorInfo = doc.QuerySelector("[data-testid='school-predecessors-custom-card']");
        Assert.NotNull(predecessorInfo);
        Assert.Contains("Abbas and Templecombe Church of England Primary School", predecessorInfo.TextContent);
        Assert.Contains("Predecessor School 2", predecessorInfo.TextContent);
    }

    [Fact]
    public async Task OverviewPage_SchoolOpenedInLast3YearsButHasNoPredecessors_NoPredecessorInfoShown()
    {
        // Arrange
        var overviewModel = new OverviewModel()
        {
            Urn = "143034",
            SchoolName = "St David's Church of England Academy",
            Status = EstablishmentStatus.Open,
            OpenDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-440))
        };
        _overview
            .Setup(service => service.GetOverviewAsync(
                overviewModel.Urn,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(overviewModel);

        // Act
        var doc = await Fixture.BrowseToPage(BuildUrl(overviewModel.Urn, overviewModel.SchoolName, _pageRoute));

        // Assert
        //Assert.Contains(overviewModel.SchoolName, doc.GetRowContentByIdAndKey("school-details-summary", "Name"));
        var predecessorInfo = doc.QuerySelector("[data-testid='school-predecessors-custom-card']");
        Assert.Null(predecessorInfo);
    }

    [Fact]
    public async Task OverviewPage_SchoolClosedAndHasSuccessors_ShowsSchoolSuccessorInfo()
    {
        // Arrange
        var overviewModel = new OverviewModel()
        {
            Urn = "123775",
            SchoolName = "Abbas and Templecombe Church of England Primary School",
            Status = EstablishmentStatus.Closed,
            Successors = new List<EstablishmentLinkModel>()
            {
                new EstablishmentLinkModel()
                {
                    Urn = "130051",
                    Name = "Abbas and Templecombe Church of England Primary School"
                },
                new EstablishmentLinkModel()
                {
                    Urn = "123457",
                    Name = "Successor School 2"
                }
            }
        };
        _overview
            .Setup(service => service.GetOverviewAsync(
                overviewModel.Urn,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(overviewModel);

        // Act
        var doc = await Fixture.BrowseToPage(BuildUrl(overviewModel.Urn, overviewModel.SchoolName, _pageRoute));

        // Assert
        //Assert.Contains(overviewModel.SchoolName, doc.GetRowContentByIdAndKey("school-details-summary", "Name"));
        var successorInfo = doc.QuerySelector("[data-testid='school-closed-custom-card']");
        Assert.NotNull(successorInfo);
        Assert.Contains("Abbas and Templecombe Church of England Primary School", successorInfo.TextContent);
        Assert.Contains("Successor School 2", successorInfo.TextContent);
    }

    [Fact]
    public async Task OverviewPage_SchoolClosedButHasNoSuccessors_ShowsNoSchoolSuccessorInfo()
    {
        // Arrange
        var overviewModel = new OverviewModel()
        {
            Urn = "143034",
            SchoolName = "St David's Church of England Academy",
            Status = EstablishmentStatus.Closed,
        };
        _overview
            .Setup(service => service.GetOverviewAsync(
                overviewModel.Urn,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(overviewModel);

        // Act
        var doc = await Fixture.BrowseToPage(BuildUrl(overviewModel.Urn, overviewModel.SchoolName, _pageRoute));

        // Assert
        //Assert.Contains(overviewModel.SchoolName, doc.GetRowContentByIdAndKey("school-details-summary", "Name"));
        var successorInfo = doc.QuerySelector("[data-testid='school-closed-custom-card']");
        Assert.NotNull(successorInfo);
        Assert.DoesNotContain("Successor School 1", successorInfo.TextContent);
        Assert.DoesNotContain("Successor School 2", successorInfo.TextContent);
    }
}
