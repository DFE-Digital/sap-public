using Microsoft.Playwright;
using SAPPub.E2E.Tests.Helpers;
using SAPPub.E2E.Tests.Infrastructure;
using SAPPub.Playwright.Testing;
using SAPPub.Playwright.Testing.KS2.Performance.SubjectScaledScores;
using SubjectScaledScores = SAPPub.Playwright.Testing.KS2.Performance.SubjectScaledScores;

namespace SAPPub.E2E.Tests.Primary;

[Collection("Integration Tests")]
public class SubjectScaledScoresTests() : BasePageTest()
{
    private string BasePageUrl(string urn) => $"/school/{urn}";
    private string pageUnderTest => "primary-performance/subject-scaled-scores";

    [Theory]
    [InlineData("100019", "109", "109", "110", "109", "111", "111")]
    [InlineData("100241", "105", "104", "105", "104", "108", "105")]
    [InlineData("100353", "113", "111", "114", "111", "114", "112")]
    [InlineData("100448", "103", "105", "105", "101", "104", "104")]
    [InlineData("100500", "110", "107", "109", "106", "111", "109")]
    [InlineData("100674", "108", "106", "109", "106", "110", "110")]
    public async Task ShowsExpectedSchoolData(
        string urn,
        string readingPrevious2, string mathsPrevious2,
        string readingPrevious1, string mathsPrevious1,
        string readingCurrent, string mathsCurrent)
    {
        // Arrange && Act
        var response = await Page.GotoAsync(BasePageUrl(urn));
        Assert.NotNull(response);
        var _ = await Page.GotoPage(response.Url, pageUnderTest);

        // Act
        // 'reading' table
        await Page.ClickAsync(SubjectScaledScores.PageConstants.ReadShowDataOverTimeBtnId);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Page.ClickAsync(SubjectScaledScores.PageConstants.ReadDataOverTimeShowAsTableBtnId);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        // 'maths' table
        await Page.ClickAsync(SubjectScaledScores.PageConstants.MathsShowDataOverTimeBtnId);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await Page.ClickAsync(SubjectScaledScores.PageConstants.MathsDataOverTimeShowAsTableBtnId);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var schoolData = await Page.GetTableRowValuesAsync(SubjectScaledScores.PageConstants.ReadDataOverTimeTableId, "School");
        Assert.Equal(readingPrevious2, schoolData[0]);
        Assert.Equal(readingPrevious1, schoolData[1]);
        Assert.Equal(readingCurrent, schoolData[2]);

        schoolData = await Page.GetTableRowValuesAsync(SubjectScaledScores.PageConstants.MathsDataOverTimeTableId, "School");
        Assert.Equal(mathsPrevious2, schoolData[0]);
        Assert.Equal(mathsPrevious1, schoolData[1]);
        Assert.Equal(mathsCurrent, schoolData[2]);
    }

    [Theory]
    [InlineData("100019", "111", "111", "110", "111", "111", "110", "112", "111", "105", "106")]
    [InlineData("100241", "106", "103", "108", "107", "104", "106", "105", "108", "102", "104")]
    [InlineData("100353", "113", "111", "114", "114", "112", "114", "112", "114", "110", "111")]
    [InlineData("100448", "103", "105", "100", "107", "101", "99", "104", "104", "Not available", "Not available")]
    [InlineData("100500", "111", "108", "112", "110", "110", "113", "109", "111", "106", "112")]
    [InlineData("100674", "112", "108", "110", "110", "110", "110", "110", "111", "104", "106")]
    public async Task ShowsExpectedSchoolBreakdownData(
        string urn,
        string mathsBoys, string mathsGirls, string readingBoys, string readingGirls,
        string mathsEAL, string readingEAL,
        string mathsNonMobile, string readingNonMobile,
        string mathsDisadvantaged, string readingDisadvantaged)
    {
        // Arrange && Act
        var response = await Page.GotoAsync(BasePageUrl(urn));
        Assert.NotNull(response);
        var _ = await Page.GotoPage(response.Url, pageUnderTest);

        // Act
        await Page.ExpandAccordionByIdAsync(SubjectScaledScores.PageConstants.ScaledScoresByPupilCharacteristicAccordionId);
        await Page.ExpandDetailsAsync("Compare with non-disadvantaged pupils");

        var schoolData = await Page.GetTableRowValuesAsync(SubjectScaledScores.PageConstants.GirlsBoysTableId, "Girls");
        Assert.Equal(readingGirls, schoolData[0]);
        Assert.Equal(mathsGirls, schoolData[1]);

        schoolData = await Page.GetTableRowValuesAsync(SubjectScaledScores.PageConstants.GirlsBoysTableId, "Boys");
        Assert.Equal(readingBoys, schoolData[0]);
        Assert.Equal(mathsBoys, schoolData[1]);

        schoolData = await Page.GetTableRowValuesAsync(SubjectScaledScores.PageConstants.EalTableId, "Pupils with EAL");
        Assert.Equal(readingEAL, schoolData[0]);
        Assert.Equal(mathsEAL, schoolData[1]);

        schoolData = await Page.GetTableRowValuesAsync(SubjectScaledScores.PageConstants.NonMobileTableId, "Non-mobile pupils");
        Assert.Equal(readingNonMobile, schoolData[0]);
        Assert.Equal(mathsNonMobile, schoolData[1]);

        schoolData = await Page.GetTableRowValuesAsync(SubjectScaledScores.PageConstants.DisadvantagedPupilsTableId, "School");
        Assert.Equal(readingDisadvantaged, schoolData[0]);
        Assert.Equal(mathsDisadvantaged, schoolData[1]);
    }
}
