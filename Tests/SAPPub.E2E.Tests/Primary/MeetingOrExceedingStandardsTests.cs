using Microsoft.Playwright;
using SAPPub.E2E.Tests.Helpers;
using SAPPub.E2E.Tests.Infrastructure;
using SAPPub.Playwright.Testing;
using SAPPub.Playwright.Testing.KS2;

namespace SAPPub.E2E.Tests.Primary;

[Collection("Integration Tests")]
public class MeetingOrExceedingStandardsTests() : BasePageTest()
{
    private string BasePageUrl(string urn) => $"/school/{urn}";
    private string pageUnderTest => "primary-performance/meeting-or-exceeding-standards";

    private static string FormatPercentage(string value) =>
        value == "Not available" ? value : $"{value}%";

    // TODO :
    // England average for the tables
    [Theory]
    [InlineData("100019", "77", "30", "83", "15", "75", "20")]
    [InlineData("100241", "77", "13", "72", "16", "63", "19")]
    [InlineData("100353", "95", "44", "91", "44", "87", "27")]
    [InlineData("100448", "62", "3", "57", "4", "68", "11")]
    [InlineData("100500", "92", "24", "90", "14", "70", "3")]
    [InlineData("100674", "79", "19", "69", "9", "71", "9")]
    public async Task TableShowsYearData(
        string urn, 
        string expectedCurrent, string higherCurrent, 
        string expectedPrevious, string higherPrevious, 
        string expectedPrevious2, string higherPrevious2)
    {
        // Arrange && Act
        var response = await Page.GotoAsync(BasePageUrl(urn));
        Assert.NotNull(response);
        var _ = await Page.GotoPage(response.Url, pageUnderTest);

        // Act
        // Click Show data over time button
        await Page.ClickAsync(PageConstants.ShowDataOverTimeBtnId);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // and click Show as a table button
        await Page.ClickAsync(PageConstants.DataOverTimeShowAsTableBtnId);
        await Assertions.Expect(Page.Locator(PageConstants.DataOverTimeTableId)).ToBeVisibleAsync();

        await Page.ClickAsync(PageConstants.ExsShowDataOverTimeBtnId);
        await Page.ClickAsync(PageConstants.ExsDataOverTimeShowAsTableBtnId);
        await Assertions.Expect(Page.Locator(PageConstants.ExsDataOverTimeTableId)).ToBeVisibleAsync();

        var schoolData = await Page.GetTableRowValuesAsync(PageConstants.DataOverTimeTableId, "School");
        Assert.Equal(FormatPercentage(expectedPrevious2), schoolData[0]);
        Assert.Equal(FormatPercentage(expectedPrevious), schoolData[1]);
        Assert.Equal(FormatPercentage(expectedCurrent), schoolData[2]);

        schoolData = await Page.GetTableRowValuesAsync(PageConstants.ExsDataOverTimeTableId, "School");
        Assert.Equal(FormatPercentage(higherPrevious2), schoolData[0]);
        Assert.Equal(FormatPercentage(higherPrevious), schoolData[1]);
        Assert.Equal(FormatPercentage(higherCurrent), schoolData[2]);
    }

    [Theory]
    [InlineData("100019", "72", "13", "73", "15", "75", "16")] 
    [InlineData("100241", "74", "15", "76", "17", "74", "17")]
    [InlineData("100353", "75", "17", "77", "20", "78", "20")]
    [InlineData("100448", "67", "12", "67", "13", "72", "14")]
    [InlineData("100500", "72", "15", "75", "19", "75", "20")]
    [InlineData("100674", "63", "9", "68", "10", "69", "12")]
    public async Task TableShowsLaYearData(
        string urn,
        string expectedPrevious2, string higherPrevious2,
        string expectedPrevious, string higherPrevious,
        string expectedCurrent, string higherCurrent)

    {
        // Arrange && Act
        var response = await Page.GotoAsync(BasePageUrl(urn));
        Assert.NotNull(response);
        var _ = await Page.GotoPage(response.Url, pageUnderTest);

        // Act
        // Click Show data over time button
        await Page.ClickAsync(PageConstants.ShowDataOverTimeBtnId);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // and click Show as a table button
        await Page.ClickAsync(PageConstants.DataOverTimeShowAsTableBtnId);
        await Assertions.Expect(Page.Locator(PageConstants.DataOverTimeTableId)).ToBeVisibleAsync();

        await Page.ClickAsync(PageConstants.ExsShowDataOverTimeBtnId);
        await Page.ClickAsync(PageConstants.ExsDataOverTimeShowAsTableBtnId);
        await Assertions.Expect(Page.Locator(PageConstants.ExsDataOverTimeTableId)).ToBeVisibleAsync();

        // The LA extracts contain no combined reading, writing and maths results for any of the three years.
        var laData = await Page.GetTableRowValuesAsync(PageConstants.DataOverTimeTableId, 1);
        Assert.Equal($"{expectedPrevious2}%", laData[0]);
        Assert.Equal($"{expectedPrevious}%", laData[1]);
        Assert.Equal($"{expectedCurrent}%", laData[2]);

        laData = await Page.GetTableRowValuesAsync(PageConstants.ExsDataOverTimeTableId, 1);
        Assert.Equal($"{higherPrevious2}%", laData[0]);
        Assert.Equal($"{higherPrevious}%", laData[1]);
        Assert.Equal($"{higherCurrent}%", laData[2]);
    }

    // TODO :
    // England disadvantaged
    [Theory]
    [InlineData("100019", "75", "78", "20", "37", "76", "30", "81", "33", "50", "7")]
    [InlineData("100241", "83", "71", "14", "13", "62", "10", "79", "14", "64", "4")]
    [InlineData("100353", "90", "97", "43", "45", "96", "48", "95", "45", "100", "8")]
    [InlineData("100448", "50", "73", "7", "0", "60", "10", "62", "3", "Not available", "Not available")]
    [InlineData("100500", "89", "94", "22", "25", "100", "33", "92", "25", "100", "0")]
    [InlineData("100674", "84", "74", "20", "19", "89", "11", "80", "20", "50", "0")]
    public async Task TableShowsBreakdownsData(
        string urn,
        string expectedBoys, string expectedGirls, string higherBoys, string higherGirls,
        string expectedEAL, string higherEAL, string expectedNonMobile, string higherNonMobile,
        string expectedDisadvantaged, string higherDisadvantaged)
    {
        // each breakdown table has a 'All pupils at the school' row that replicates the data in the 
        // first 2 tables, so that check is not replicated here
        // Arrange && Act
        var response = await Page.GotoAsync(BasePageUrl(urn));
        Assert.NotNull(response);
        var _ = await Page.GotoPage(response.Url, pageUnderTest);

        // Act
        await Page.ExpandAccordionByIdAsync(PageConstants.MeetingOrExceedingStandardsByPupilCharacteristicAccordionId);
        await Page.ExpandDetailsAsync("Compare with non-disadvantaged pupils");

        var schoolData = await Page.GetTableRowValuesAsync(PageConstants.GirlsBoysTableId, "Girls");
        Assert.Equal(FormatPercentage(expectedGirls), schoolData[0]);
        Assert.Equal(FormatPercentage(higherGirls), schoolData[1]);

        schoolData = await Page.GetTableRowValuesAsync(PageConstants.GirlsBoysTableId, "Boys");
        Assert.Equal(FormatPercentage(expectedBoys), schoolData[0]);
        Assert.Equal(FormatPercentage(higherBoys), schoolData[1]);

        schoolData = await Page.GetTableRowValuesAsync(PageConstants.EalTableId, "Pupils with EAL");
        Assert.Equal(FormatPercentage(expectedEAL), schoolData[0]);
        Assert.Equal(FormatPercentage(higherEAL), schoolData[1]);

        schoolData = await Page.GetTableRowValuesAsync(PageConstants.NonMobileTableId, "Non-mobile pupils");
        Assert.Equal(FormatPercentage(expectedNonMobile), schoolData[0]);
        Assert.Equal(FormatPercentage(higherNonMobile), schoolData[1]);

        schoolData = await Page.GetTableRowValuesAsync(PageConstants.DisadvantagedPupilsTableId, "School");
        Assert.Equal(FormatPercentage(expectedDisadvantaged), schoolData[0]);
        Assert.Equal(FormatPercentage(higherDisadvantaged), schoolData[1]);
    }

    [Theory]
    [InlineData("100019", "85", "24")]      // camden
    [InlineData("100241", "83", "26")]      // hackney
    [InlineData("100353", "86", "29")]      // Hammersmith and fulham
    [InlineData("100448", "82", "23")]      // Islington
    [InlineData("100500", "84", "28")]      // Kensington and chelsea
    [InlineData("100674", "78", "16")]      // Lewisham
    public async Task NonDisadvantagedLa_Expected(string urn, string expected, string higher)
    {
        // Arrange && Act
        var response = await Page.GotoAsync(BasePageUrl(urn));
        Assert.NotNull(response);
        var _ = await Page.GotoPage(response.Url, pageUnderTest);

        // Act
        await Page.ExpandAccordionByIdAsync(PageConstants.MeetingOrExceedingStandardsByPupilCharacteristicAccordionId);
        await Page.ExpandDetailsAsync("Compare with non-disadvantaged pupils");

        var laData = await Page.GetTableRowValuesAsync(PageConstants.NonDisadvantagedPupilsTableId, 0);
        Assert.Equal($"{expected}%", laData[0]);
        Assert.Equal($"{higher}%", laData[1]);
    }
}
