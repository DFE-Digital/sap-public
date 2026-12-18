using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;
using SAPPub.Web.Tests.UI.Helpers;
using SAPPub.Web.Tests.UI.Infrastructure;

namespace SAPPub.Web.Tests.UI;

[Collection("Playwright Tests")]
public class AccessibilityTests(WebApplicationSetupFixture fixture) : BasePageTest(fixture)
{
    private List<string> _pageUrls = new List<string>
    {
        // common pages
        "school/105574/loreto-high-school-chorlton/overview",
        "school/137552/stewards-academy-science-specialist-harlow/overview",
        "school/100273/saint-paul-roman-catholic-infant-school/overview",
        "school/107564/todmorden-high-school/overview",
        "school/145744/abbey-park-school/overview",

        "school/105574/loreto-high-school-chorlton/about",
        "school/137552/stewards-academy-science-specialist-harlow/about",
        "school/100273/saint-paul-roman-catholic-infant-school/about",
        "school/107564/todmorden-high-school/about",
        "school/145744/abbey-park-school/about",

        // primary pages
        "school/143034/st-pauls-church-of-england-academy/primary-performance/pupil-progress/all-pupils",
        "school/143034/st-pauls-church-of-england-academy/primary-performance/pupil-progress/disadvantaged-pupils",
        "school/143034/st-pauls-church-of-england-academy/primary-performance/pupil-progress/english-as-additional-language",
        "school/143034/st-pauls-church-of-england-academy/primary-performance/pupil-progress/girls-and-boys",
        "school/143034/st-pauls-church-of-england-academy/primary-performance/pupil-progress/different-starting-points",
        "school/143034/st-pauls-church-of-england-academy/primary-performance/pupil-progress/non-mobile-pupils",
        "school/143034/st-pauls-church-of-england-academy/primary-performance/meeting-or-exceeding-standards",
        "school/143034/st-pauls-church-of-england-academy/primary-performance/subject-scaled-scores",
        "school/143034/st-pauls-church-of-england-academy/primary-performance/additional-measures",
        "school/143034/st-pauls-church-of-england-academy/admissions/primary",
        "school/143034/st-pauls-church-of-england-academy/curriculum/primary",

        // secondary pages
        "school/105574/loreto-high-school-chorlton/secondary-performance/progress-attainment",
        "school/105574/loreto-high-school-chorlton/secondary-performance/english-and-maths",
        "school/105574/loreto-high-school-chorlton/secondary-performance/english-and-maths/grade-5-and-above",
        "school/100273/saint-paul-roman-catholic-infant-school/secondary-performance/english-and-maths",
        "school/105574/loreto-high-school-chorlton/secondary-performance/subjects-entered",
        "school/105574/loreto-high-school-chorlton/admissions/secondary",
        "school/100273/saint-paul-roman-catholic-infant-school/admissions/secondary",
        "school/107564/todmorden-high-school/admissions/secondary",
        "school/105574/loreto-high-school-chorlton/attendance",
        "school/105574/loreto-high-school-chorlton/secondary-performance/additional-measures",
        "school/105574/loreto-high-school-chorlton/curriculum/secondary",
        "school/100273/saint-paul-roman-catholic-infant-school/curriculum/secondary",
        "school/105574/loreto-high-school-chorlton/destinations/secondary",
        "school/100273/saint-paul-roman-catholic-infant-school/destinations/secondary",

        // 16-19 pages
        "school/105574/loreto-high-school-chorlton/destinations/16-to-19",

        // search pages
        "search",
        "search/results?NameSearchTerm=secondary%20school&Distance=3&PageNumber=1",
        "search/results?NameSearchTerm=xyz&Distance=3&PageNumber=1",

        // miscellaneous pages
        "",
        "Cookies/Preferences",

        // my schools pages
        "my-schools/view",
        "my-schools/no-schools-added",

        // compare secondary pages
        "compare/secondary/about-your-schools?urns=105574&urns=107564",
        "compare/secondary/pupil-attainment?urns=100279&urns=145179",
        "compare/secondary/english-and-maths-results?urns=105574&urns=137020",
        "compare/secondary/destinations-after-year-11?urns=105574&urns=107564",
        "school/130499/holy-cross-college/16-to-19-performance/level-3-qualifications/alevel",
        "school/130499/holy-cross-college/16-to-19-performance/level-3-qualifications/advanced",
        "school/130499/holy-cross-college/16-to-19-performance/level-3-qualifications/appliedgeneral",
        "school/130499/holy-cross-college/16-to-19-performance/level-3-qualifications/techlevel",
        "school/130499/holy-cross-college/16-to-19-performance/level-2-qualifications/techcert"
    };

    [Fact]
    public async Task Page_AccessibilityTest()
    {
        var cookieListOfUrns = new List<string> { "105574", "107564", "137020", "100279", "145179" };

        await Page.Context.ClearCookiesAsync();
        await Page.Context.AddCookiesAsync([new Cookie { Name = "MySchoolsList", Value = String.Join(",", cookieListOfUrns), Domain = "127.0.0.1", Path = "/", SameSite = SameSiteAttribute.Lax, Secure = true }]);

        var violationCount = 0;

        foreach (var pageUrl in _pageUrls)
        {
            await Page.GotoAsync(pageUrl);
            var pageTitle = await Page.TitleAsync();
            Assert.False(pageTitle.Contains("Page not found"), $"Request for page {pageUrl} returned {pageTitle}");
            violationCount += await WriteAccessibilityReport(pageUrl);
        }

        // Future TODO if required. Uncomment this line if we want to fail the tests on Accessibility issues. For now, any violations are simply logged
        // Assert.Equal(0, violationCount);
    }

    private async Task<int> WriteAccessibilityReport(string pageName)
    {
        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        var axeResult = await Page.RunAxe(new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions { Type = "tag", Values = ["wcag2a", "wcag2aa"] }
        });

        AccessibilityReportHelper.AddViolations(pageName, Page.Url, axeResult.Violations);

        return axeResult.Violations.Length;
    }
}