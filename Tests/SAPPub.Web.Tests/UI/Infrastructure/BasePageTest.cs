using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace SAPPub.Web.Tests.UI.Infrastructure;

public abstract class BasePageTest : PageTest
{
    private readonly WebApplicationSetupFixture _fixture;
    protected string BaseUrl { get; set; }

    // ReSharper disable once ConvertToPrimaryConstructor
    protected BasePageTest(WebApplicationSetupFixture fixture)
    {
        _fixture = fixture;
        BaseUrl = _fixture.BaseUrl;
    }

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            BaseURL = _fixture.BaseUrl.TrimEnd('/'),
            IgnoreHTTPSErrors = true,
            ViewportSize = new() { Width = 1280, Height = 1080 },
            Locale = "en-GB",
            TimezoneId = "Europe/London",
            JavaScriptEnabled = true
        };
    }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        Page.SetDefaultTimeout((float)TimeSpan.FromSeconds(60).TotalMilliseconds);
        Page.SetDefaultNavigationTimeout((float)TimeSpan.FromSeconds(100).TotalMilliseconds);
    }

    public async Task WaitForSearchInputsAsync(int timeoutMs = 5000)
    {
        var selector = "input[name='__Query'], input[name='Query'][type='hidden'], input[name='Query']";
        await Page.WaitForSelectorAsync(selector, new() { Timeout = timeoutMs });
        await Page.WaitForTimeoutAsync(100);
    }

    public async Task<ILocator> GetQueryInputLocatorAsync(int checkTimeoutMs = 1000)
    {
        var jsLocator = Page.Locator("input[name='__Query']");
        try
        {
            if (await jsLocator.CountAsync() > 0)
            {
                var isVisible = await jsLocator.IsVisibleAsync();
                if (isVisible) return jsLocator;
            }

            var serverLocator = Page.Locator("input[name='Query']");
            if (await serverLocator.CountAsync() > 0) return serverLocator;

            var found = await Page.WaitForSelectorAsync("input[name='__Query'], input[name='Query']", new() { Timeout = checkTimeoutMs });
            if (found != null)
            {
                var nameAttr = await found.GetAttributeAsync("name");
                if (nameAttr == "__Query")
                    return Page.Locator("input[name='__Query']");
                return Page.Locator("input[name='Query']");
            }
            return Page.Locator("input[name='Query']");
        }
        catch
        {
            return Page.Locator("input[name='Query']");
        }
    }

    public async Task SkipContents_AccessibilityNavigation(string url)
    {
        await Page.GotoAsync(url);
        await SkipCookieBanner();
        await Page.Keyboard.PressAsync("Tab");

        var firstSkipLinkText = await GetActiveElementPropertyAsync("textContent");
        await AssertFocusedSkipLinkIsVisibleAsync();

        if (firstSkipLinkText == "Skip to profile navigation")
        {
            Assert.EndsWith("#profile-navigation", await GetActiveElementPropertyAsync("href"));

            await Page.Keyboard.PressAsync("Tab");
            Assert.Equal("Skip to main content", await GetActiveElementPropertyAsync("textContent"));
            Assert.EndsWith("#guide-contents", await GetActiveElementPropertyAsync("href"));
            await AssertFocusedSkipLinkIsVisibleAsync();

            await Page.Keyboard.PressAsync("Enter");
            Assert.Equal("guide-contents", await GetActiveElementPropertyAsync("id"));

            await Page.GotoAsync(url);
            await SkipCookieBanner();
            await Page.Keyboard.PressAsync("Tab");
            await Page.Keyboard.PressAsync("Enter");
            Assert.Equal("profile-navigation", await GetActiveElementPropertyAsync("id"));
        }
        else
        {
            Assert.Equal("Skip to main content", firstSkipLinkText);
            Assert.EndsWith("#main-content", await GetActiveElementPropertyAsync("href"));
            await Page.Keyboard.PressAsync("Enter");
            Assert.Equal("main-content", await GetActiveElementPropertyAsync("id"));
        }

        await Page.Keyboard.PressAsync("Tab");
        Assert.Equal("Skip to main content", await GetActiveElementPropertyAsync("textContent"));
        Assert.EndsWith("#guide-contents", await GetActiveElementPropertyAsync("href"));
        await AssertFocusedSkipLinkIsVisibleAsync();
        await Page.Keyboard.PressAsync("Enter");
        Assert.Equal("guide-contents", await GetActiveElementPropertyAsync("id"));
        await Page.Keyboard.PressAsync("Tab");
    }

    public async Task ProfileSkipsLinks_AccessibilityNavigation(string url)
    {
        await SkipContents_AccessibilityNavigation(url);
    }

    private async Task SkipCookieBanner()
    {
        await Page.Keyboard.PressAsync("Tab");
        await Page.Keyboard.PressAsync("Tab");
        await Page.Keyboard.PressAsync("Tab");
    }

    private async Task AssertFocusedSkipLinkIsVisibleAsync()
    {
        var focusedSkipLink = Page.Locator("a.govuk-skip-link:focus");
        Assert.True(await focusedSkipLink.IsVisibleAsync());
        var isInViewport = await focusedSkipLink.EvaluateAsync<bool>(
            "element => { const bounds = element.getBoundingClientRect(); return bounds.width > 0 && bounds.height > 0 && bounds.top >= 0 && bounds.bottom <= window.innerHeight; }");
        Assert.True(isInViewport);
    }

    private async Task<string> GetActiveElementPropertyAsync(string propertyName)
    {
        var activeElement = await Page.EvaluateHandleAsync("document.activeElement");
        var prop = await activeElement.GetPropertyAsync(propertyName);
        return await prop.JsonValueAsync<string>();
    }
}
