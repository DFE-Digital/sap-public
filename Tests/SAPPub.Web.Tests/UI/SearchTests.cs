using Microsoft.Playwright;
using SAPPub.Web.Tests.UI.Infrastructure;

namespace SAPPub.Web.Tests.UI;

[Collection("Playwright Tests")]
public class SearchTests(WebApplicationSetupFixture fixture) : BasePageTest(fixture)
{
    private string _pageUrl = "search";

    [Fact]
    public async Task SearchPage_LoadsSuccessfully()
    {
        // Arrange && Act
        var response = await Page.GotoAsync(_pageUrl);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
    }

    [Fact]
    public async Task SearchPage_Has_NotificationBannner()
    {
        // Arrange && Act
        var response = await Page.GotoAsync(_pageUrl);

        var banner = Page.Locator(".govuk-notification-banner");
        var isBannerVisible = await banner.IsVisibleAsync();

        var bannerElement = Page.Locator(".govuk-notification-banner__content p.govuk-notification-banner__heading");
        var bannerText = await bannerElement.InnerTextAsync();

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);

        Assert.True(isBannerVisible);
        Assert.Equal("Help us improve this service by signing up to take part in our research \n(opens in a new tab)\n.", bannerText);

        var locator = Page.Locator($"#banner-link");
        string? hrefValue = await locator.GetAttributeAsync("href");
        Assert.NotNull(hrefValue);
        Assert.Equal("https://forms.cloud.microsoft/pages/responsepage.aspx?id=yXfS-grGoU2187O4s0qC-bvgNBlcYPxAqCMfEzVBipNUMUVSQlFLS0hFMlFROTVQNFRZVEFOQ1NTMy4u&route=shorturl", hrefValue);
    }

    [Fact]
    public async Task SearchPage_EnterSchoolName_ShowsViewWithResults()
    {
        // Arrange
        var searchTerm = "secondary school";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#NameSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#NameSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        // assert that at least one search result is displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count > 0, "Expected at least one search result, but found none.");
    }

    [Fact]
    public async Task SearchPage_EnterSchoolName_NoResults_ShowsViewWithNoResults()
    {
        // Arrange
        var searchTerm = "xyz";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#NameSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#NameSearchTerm ");
        Assert.Equal(searchTerm, searchBoxValue);

        // assert no list items are displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count == 0, "Expected no search results, but found some.");

        // assert that the no results message is displayed
        var noResultsMessage = await Page.Locator("[data-testid='no-results-heading']").InnerTextAsync();
        Assert.Contains("Try another search", noResultsMessage);

        var pagination = Page.Locator(".govuk-pagination");
        var paginationIsVisible = await pagination.IsVisibleAsync();

        Assert.False(paginationIsVisible, "Pagination should not be visible when no results");
    }

    [Theory]
    [InlineData("M21 7SW")]
    [InlineData("M21 7SW ")]
    [InlineData(" M21 7SW")]
    [InlineData(" M21 7SW ")]
    [InlineData("    M21 7SW    ")]
    public async Task SearchPage_EnterValidPostcode_ShowsViewWithResults(string searchTerm)
    {
        // Arrange
        FakeEstablishmentSearchRepository.CurrentTestPostcode = searchTerm.Trim();
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#LocationSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        var content = await Page.ContentAsync();
        
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#LocationSearchTerm");
        Assert.Equal(searchTerm.Trim(), searchBoxValue);

        // assert that at least one search result is displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count > 0, "Expected at least one search result, but found none.");

        var pagination = Page.Locator(".govuk-pagination");
        var paginationIsVisible = await pagination.IsVisibleAsync();

        Assert.False(paginationIsVisible, "Pagination should not be visible when there are no multiple pages");
    }

    [Fact]
    public async Task SearchPage_EnterInvalidPostcode_ShowsViewWithErrorMessge()
    {
        // Arrange
        var searchTerm = "NE1";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#LocationSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#LocationSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        // error box is displayed with correct message
        var errorLink = Page.Locator(".govuk-error-summary__list a[href='#LocationSearchTerm']");
        Assert.Equal("Enter a full postcode", await errorLink.InnerTextAsync());

        // assert no list items are displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count == 0, "Expected no search results, but found some.");

        var pagination = Page.Locator(".govuk-pagination");
        var paginationIsVisible = await pagination.IsVisibleAsync();

        Assert.False(paginationIsVisible, "Pagination should not be visible when there are validation errors");
    }

    [Fact]
    public async Task SearchPage_Enter_Closed_SchoolName_ShowsViewWithResults()
    {
        // Arrange
        var searchTerm = "Todmorden High School";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#NameSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#NameSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        // assert that at least one search result is displayed
        var rows = Page.GetByTestId("school-closed-tag");

        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count == 1, "Expected one closed school, but found more than one.");

        var value = await rows.First.TextContentAsync();
        Assert.NotNull(value);
        Assert.Equal("Closed in March 2025", value.Trim());
    }

    [Fact]
    public async Task SearchPage_Enter_SchoolName_Shows_Results_With_Pagination()
    {
        // Arrange
        var searchTerm = "Secondary school";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#NameSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#NameSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        // assert pagination
        var pagination = Page.Locator(".govuk-pagination");
        var paginationIsVisible = await pagination.IsVisibleAsync();

        Assert.True(paginationIsVisible);
    }

    [Fact]
    public async Task SearchResultsPage_With_Pagination_Has_PageNumbers()
    {
        // Arrange
        var searchTerm = "Secondary school";

        // Act
        await Page.GotoAsync($"{_pageUrl}/results?NameSearchTerm={searchTerm}");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // assert
        var pagination = Page.Locator(".govuk-pagination");
        var paginationIsVisible = await pagination.IsVisibleAsync();

        var paginationItems = Page.Locator(".govuk-pagination__item");
        var itemsCount = await paginationItems.CountAsync();

        Assert.True(paginationIsVisible);
        Assert.True(itemsCount > 0);
    }

    [Fact]
    public async Task SearchResultsPage_With_Pagination_FirstPage_HasNoPreviousLink()
    {
        // Arrange
        var searchTerm = "Secondary school";
        await Page.GotoAsync($"{_pageUrl}/results?NameSearchTerm={searchTerm}&PageNumber=1");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var pagination = Page.Locator(".govuk-pagination");
        var paginationIsVisible = await pagination.IsVisibleAsync();

        var previousLink = Page.Locator(".govuk-pagination__prev");
        var isPreviousLinkVisible = await previousLink.IsVisibleAsync();

        // assert pagination
        Assert.True(paginationIsVisible);
        Assert.False(isPreviousLinkVisible);
    }

    [Fact]
    public async Task SearchResultsPage_With_Pagination_HasPreviousLink()
    {
        // Arrange
        var searchTerm = "Secondary school";
        await Page.GotoAsync($"{_pageUrl}/results?NameSearchTerm={searchTerm}&PageNumber=2");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var pagination = Page.Locator(".govuk-pagination");
        var paginationIsVisible = await pagination.IsVisibleAsync();

        var previousLink = Page.Locator(".govuk-pagination__prev");
        var isPreviousLinkVisible = await previousLink.IsVisibleAsync();

        // assert pagination
        Assert.True(paginationIsVisible);
        Assert.True(isPreviousLinkVisible);
    }

    [Fact]
    public async Task SearchResultsPage_With_Pagination_HasNextLink()
    {
        // Arrange
        var searchTerm = "Secondary school";
        await Page.GotoAsync($"{_pageUrl}/results?NameSearchTerm={searchTerm}&PageNumber=1");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var pagination = Page.Locator(".govuk-pagination");
        var paginationIsVisible = await pagination.IsVisibleAsync();

        var nextLink = Page.Locator(".govuk-pagination__next");
        var isNextLinkVisible = await nextLink.IsVisibleAsync();

        // assert pagination
        Assert.True(paginationIsVisible);
        Assert.True(isNextLinkVisible);
    }

    [Fact]
    public async Task SearchResultsPage_With_Pagination_HasNoNextLink()
    {
        // Arrange
        var searchTerm = "Secondary school";
        await Page.GotoAsync($"{_pageUrl}/results?NameSearchTerm={searchTerm}&PageNumber=2");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var pagination = Page.Locator(".govuk-pagination");
        var paginationIsVisible = await pagination.IsVisibleAsync();

        var nextLink = Page.Locator(".govuk-pagination__next");
        var isNextLinkVisible = await nextLink.IsVisibleAsync();

        // assert pagination
        Assert.True(paginationIsVisible);
        Assert.False(isNextLinkVisible);
    }

    [Fact]
    public async Task SearchResultsPage_With_Pagination_Click_Next_Link()
    {
        // Arrange
        var searchTerm = "Secondary school";
        await Page.GotoAsync($"{_pageUrl}/results?NameSearchTerm={searchTerm}&PageNumber=1");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var previousLink = Page.Locator(".govuk-pagination__next a");

        // Act
        await previousLink.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // assert 
        Assert.Contains("pageNumber=2", Page.Url);
    }

    [Fact]
    public async Task SearchResultsPage_With_Pagination_Click_Previous_Link()
    {
        // Arrange
        var searchTerm = "Secondary school";
        await Page.GotoAsync($"{_pageUrl}/results?NameSearchTerm={searchTerm}&PageNumber=2");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var previousLink = Page.Locator(".govuk-pagination__prev a");

        // Act
        await previousLink.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // assert 
        Assert.Contains("pageNumber=1", Page.Url);
    }

    [Theory]
    [InlineData("primary")]
    [InlineData("secondary")]
    [InlineData("16-to-19")]
    [InlineData("all-through")]
    public async Task SearchPage_FilterOnPhase_ShowsViewWithResults(string phase)
    {
        // Arrange
        var searchTerm = "secondary school";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#NameSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.SetCheckedAsync($"#phase-{phase}", true);
        await Page.ClickAsync("#filterSubmit1");


        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#NameSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        Assert.True(await Page.IsCheckedAsync($"#phase-{phase}"));

        // assert that at least one search result is displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count > 0, "Expected at least one search result, but found none.");

    }

    [Fact]
    public async Task SearchPage_FilterOnPhase_Multiple_ShowsViewWithResults()
    {
        // Arrange
        var searchTerm = "secondary school";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#NameSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.SetCheckedAsync($"#phase-primary", true);
        await Page.SetCheckedAsync($"#phase-secondary", true);
        await Page.ClickAsync("#filterSubmit1");


        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#NameSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        Assert.True(await Page.IsCheckedAsync($"#phase-primary"));
        Assert.True(await Page.IsCheckedAsync($"#phase-secondary"));

        // assert that at least one search result is displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count > 0, "Expected at least one search result, but found none.");
    }

    [Theory]
    [InlineData("academy")]
    [InlineData("maintained-school")]
    [InlineData("independent-schools")]
    [InlineData("special-school")]
    [InlineData("college")]
    public async Task SearchPage_FilterOnSchoolType_ShowsViewWithResults(string schoolType)
    {
        // Arrange
        var searchTerm = "secondary school";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#NameSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.SetCheckedAsync($"#schooltype-{schoolType}", true);
        await Page.ClickAsync("#filterSubmit1");


        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#NameSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        Assert.True(await Page.IsCheckedAsync($"#schooltype-{schoolType}"));

        // assert that at least one search result is displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count > 0, "Expected at least one search result, but found none.");
    }

    [Fact]
    public async Task SearchPage_FilterOn_Multiple_ShowsViewWithResults()
    {
        // Arrange
        var searchTerm = "secondary school";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#NameSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.SetCheckedAsync($"#phase-primary", true);
        await Page.SetCheckedAsync($"#schooltype-maintained-school", true);
        await Page.ClickAsync("#filterSubmit1");


        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#NameSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        Assert.True(await Page.IsCheckedAsync($"#phase-primary"));
        Assert.True(await Page.IsCheckedAsync($"#schooltype-maintained-school"));

        // assert that at least one search result is displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count > 0, "Expected at least one search result, but found none.");
    }

    [Fact]
    public async Task SearchPage_FilterOnType_Multiple_ShowsViewWithResults()
    {
        // Arrange
        var searchTerm = "secondary school";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#NameSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.SetCheckedAsync($"#schooltype-academy", true);
        await Page.SetCheckedAsync($"#schooltype-maintained-school", true);
        await Page.ClickAsync("#filterSubmit1");


        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#NameSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        Assert.True(await Page.IsCheckedAsync($"#schooltype-academy"));
        Assert.True(await Page.IsCheckedAsync($"#schooltype-maintained-school"));

        // assert that at least one search result is displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count > 0, "Expected at least one search result, but found none.");
    }

    [Theory]
    [InlineData("filterSubmit1")]
    [InlineData("filterSubmit2")]
    public async Task SearchPage_FilterOnType_Submit_ButtonsWorks_ShowsViewWithResults(string buttonId)
    {
        // Arrange
        var searchTerm = "secondary school";
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#NameSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.SetCheckedAsync($"#schooltype-academy", true);
        await Page.ClickAsync($"#{buttonId}");


        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#NameSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        Assert.True(await Page.IsCheckedAsync($"#schooltype-academy"));

        // assert that at least one search result is displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count > 0, "Expected at least one search result, but found none.");
    }

    [Fact]
    public async Task SearchPage_EnterValidPostcode_AndFilter_ShowsViewWithResults()
    {
        // Arrange
        var searchTerm = "M21 7SW";
        FakeEstablishmentSearchRepository.CurrentTestPostcode = searchTerm;
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#LocationSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.SetCheckedAsync($"#schooltype-academy", true);
        await Page.ClickAsync("#filterSubmit1");

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#LocationSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        Assert.True(await Page.IsCheckedAsync($"#schooltype-academy"));

        // assert that at least one search result is displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count > 0, "Expected at least one search result, but found none.");

    }

    [Theory]
    [InlineData("5")]
    [InlineData("10")]
    public async Task SearchPage_EnterValidPostcode_Distance_AndFilter_ShowsViewWithResults(string changeDistanceValue)
    {
        // Arrange
        var searchTerm = "M21 7SW";
        FakeEstablishmentSearchRepository.CurrentTestPostcode = searchTerm;
        var response = await Page.GotoAsync(_pageUrl);

        // Act
        await Page.FillAsync("#LocationSearchTerm", searchTerm);
        await Page.ClickAsync("#search");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.SetCheckedAsync($"#schooltype-academy", true);

        await Page.SelectOptionAsync($"#Distance", changeDistanceValue);

        await Page.ClickAsync("#show-results");

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);
        // assert text box contains search term
        var searchBoxValue = await Page.InputValueAsync("#LocationSearchTerm");
        Assert.Equal(searchTerm, searchBoxValue);

        Assert.True(await Page.IsCheckedAsync($"#schooltype-academy"));

        // assert that at least one search result is displayed
        var rows = Page.Locator(".govuk-summary-list .govuk-summary-list__row");
        var rowHandles = await rows.ElementHandlesAsync();
        int count = await rows.CountAsync();
        Assert.True(count > 0, "Expected at least one search result, but found none.");

    }


    [Fact]
    public async Task SearchResults_SchoolLinkNavigatesToOverview_WhenOverviewEnabled()
    {
        await Page.GotoAsync("search");

        await Page.FillAsync(
            "#NameSearchTerm",
            "St Paul's Church of England Academy");

        await Page.ClickAsync("#search");

        await Page.WaitForLoadStateAsync(
            LoadState.NetworkIdle);

        var schoolLink =
            Page.GetByRole(
                AriaRole.Link,
                new()
                {
                    Name = "St Paul's Church of England Academy",
                    Exact = true
                })
            .First;

        await schoolLink.ClickAsync();

        await Page.WaitForLoadStateAsync(
            LoadState.DOMContentLoaded);

        await Expect(Page)
            .ToHaveURLAsync(
                new System.Text.RegularExpressions.Regex(
                    @"/school/143034/st-pauls-church-of-england-academy/overview/?$"));
    }

    [Fact]
    public async Task SchoolEntryRoute_RedirectsToOverview_WhenOverviewEnabled()
    {
        await Page.GotoAsync(
            "school/143034/st-pauls-church-of-england-academy");

        await Expect(Page)
            .ToHaveURLAsync(
                new System.Text.RegularExpressions.Regex(
                    @"/school/143034/st-pauls-church-of-england-academy/overview/?$"));
    }

    [Fact]
    public async Task SearchPage_MainContent_HasSingleMeaningfulH1AndNoEmptyHeadings()
    {
        // Act
        var response = await Page.GotoAsync(_pageUrl);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);

        var main = Page.Locator("main");

        // The page must contain exactly one H1 in its main content.
        var h1Headings = main.Locator("h1");

        await Expect(h1Headings).ToHaveCountAsync(1);

        // The H1 must meaningfully identify the page.
        await Expect(h1Headings)
            .ToHaveTextAsync("Find schools and colleges in England");

        // No headings in the page's main content should be empty.
        var headings = main.Locator("h1, h2, h3, h4, h5, h6");
        var headingCount = await headings.CountAsync();

        for (var i = 0; i < headingCount; i++)
        {
            var headingText = await headings.Nth(i).TextContentAsync();

            Assert.False(
                string.IsNullOrWhiteSpace(headingText),
                $"Heading {i + 1} in the main page content is empty.");
        }
    }

    [Fact]
    public async Task SearchPage_HasLogicalHeadingHierarchy()
    {
        // Arrange & Act
        var response = await Page.GotoAsync(_pageUrl);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(200, response.Status);

        var headings = Page.Locator("h1, h2, h3, h4, h5, h6");

        var previousLevel = 0;

        for (var i = 0; i < await headings.CountAsync(); i++)
        {
            var heading = headings.Nth(i);
            var tagName = await heading.EvaluateAsync<string>(
                "element => element.tagName");

            var level = int.Parse(tagName[1..]);

            if (previousLevel > 0)
            {
                Assert.True(
                    level <= previousLevel + 1,
                    $"Heading hierarchy skips from H{previousLevel} to H{level}.");
            }

            previousLevel = level;
        }
    }

    private static string GenerateCookieValue(int cookiesCount = 100)
    {
        return string.Join(",", Enumerable.Range(1, cookiesCount).Select(a => a.ToString()).ToList());
    }

    private static IEnumerable<Cookie> CreateMySchoolsListCookie(string cookieValue)
    {
        return [new Cookie { Name = "MySchoolsList", Value = cookieValue, Domain = "127.0.0.1", Path = "/", SameSite = SameSiteAttribute.Lax, Secure = true }];
    }
}