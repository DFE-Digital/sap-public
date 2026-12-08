using SAPPub.Core.Enums;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Core.Tests.TestBuilders;
using SAPPub.Core.ValueObjects;
using SAPPub.Web.Areas.Profiles.ViewModels.KS2;
using SAPPub.Web.Helpers;
using SAPPub.Web.Models.Config;

namespace SAPPub.Web.Tests.Unit.Areas.Profiles.Models.KS2;

public class PupilProgressSectionViewModelTests
{
    private static CodedDouble Coded(double value) => new(value, string.Empty, value.ToString());

    private static readonly ProgressBanding[] AllBandings =
        [ProgressBanding.WellAboveAverage, ProgressBanding.AboveAverage, ProgressBanding.Average, ProgressBanding.BelowAverage, ProgressBanding.WellBelowAverage];

    private static (ProgressBanding? ProgressBanding, CodedDouble Percentage)[] Percentages(double start) =>
        [.. AllBandings.Select((b, i) => ((ProgressBanding?)b, Coded(start + i)))];

    private static PupilCharacteristicBaseViewModel BuildViewModel()
    {
        var bandings = new KS2PupilPerformanceBandings
        {
            Urn = "123456",
            EstablishmentEligiblePupilCount = Coded(30),
            EstablishmentReadingEligbilityPercent = Coded(85),
            EstablishmentWritingEligbilityPercent = Coded(61),
            EstablishmentMathsEligbilityPercent = Coded(52),
            ReadingProgressBandingPercentages = Percentages(10),
            WritingProgressBandingPercentages = Percentages(20),
            MathsProgressBandingPercentages = Percentages(30)
        };

        var establishment = new EstablishmentMinimumTestBuilder().WithURN("123456").BuildServiceModel();

        return PupilCharacteristicBaseViewModel.Map(bandings, establishment, PupilCharacteristic.AllPupils, new UrlLinksOptions());
    }

    [Fact]
    public void Sections_MapEligibilityAndCoverageForEachSubject()
    {
        var sections = BuildViewModel().Sections;

        Assert.Equal(["Reading", "Writing", "Maths"], sections.Select(s => s.Subject));
        Assert.Equal(["85%", "61%", "52%"], sections.Select(s => s.PercentageOfEligiblePupilsIncluded.DisplayPercentage()));
        Assert.All(sections, s => Assert.Equal("30", s.NumberOfPupilsEligible.DisplayNumber()));
    }

    [Fact]
    public void Sections_MapBandingPercentagesForTheirOwnSubjectOnly()
    {
        var sections = BuildViewModel().Sections;

        Assert.Equal(["10%", "11%", "12%", "13%", "14%"], AllBandings.Select(b => sections[0].GetBandingPercentage(b).DisplayPercentage()));
        Assert.Equal(["20%", "21%", "22%", "23%", "24%"], AllBandings.Select(b => sections[1].GetBandingPercentage(b).DisplayPercentage()));
        Assert.Equal(["30%", "31%", "32%", "33%", "34%"], AllBandings.Select(b => sections[2].GetBandingPercentage(b).DisplayPercentage()));
    }

    [Fact]
    public void SectionsWithSubsections_MapBandingPercentages()
    {
        var sections = BuildViewModel().SectionsWithSubsections;

        Assert.Equal("10%", sections[0].GetBandingPercentage(ProgressBanding.WellAboveAverage).DisplayPercentage());
        Assert.Equal("85%", sections[0].PercentageOfEligiblePupilsIncluded.DisplayPercentage());
    }

    [Fact]
    public void GetBandingPercentage_ReturnsNotAvailable_WhenBandingMissing()
    {
        var section = BuildViewModel().Sections[0];
        var empty = new PupilProgressSectionViewModel
        {
            Subject = "Reading",
            SchoolName = "School",
            LocalAuthorityName = "LA",
            Banding = null,
            Score = section.Score,
            LocalAuthorityScore = section.LocalAuthorityScore,
            EnglandScore = section.EnglandScore,
            NumberOfPupilsEligible = section.NumberOfPupilsEligible,
            PercentageOfEligiblePupilsIncluded = section.PercentageOfEligiblePupilsIncluded,
            ProgressScore = section.ProgressScore
        };

        Assert.Equal("Not available", empty.GetBandingPercentage(ProgressBanding.Average).DisplayPercentage());
    }

    [Fact]
    public void ProgressBandingPercentageViewModel_Map_ShowsNotAvailable_ForEmptyValue()
    {
        var result = ProgressBandingPercentageViewModel.Map((ProgressBanding.Average, CodedDouble.Empty));

        Assert.Equal(ProgressBanding.Average, result.Banding);
        Assert.Equal("Not available", result.Percentage.DisplayPercentage());
    }
}
