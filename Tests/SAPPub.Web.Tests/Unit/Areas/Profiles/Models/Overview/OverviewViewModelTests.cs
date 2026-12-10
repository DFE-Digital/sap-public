using SAPPub.Core.Enums;
using SAPPub.Core.ServiceModels.Overview;
using SAPPub.Core.ValueObjects;
using SAPPub.Web.Areas.Profiles.ViewModels.Overview;

namespace SAPPub.Web.Tests.Unit.Areas.Profiles.Models.Overview;

public class OverviewViewModelTests
{
    [Fact]
    public void Map_MapsAndFormatsAllFields()
    {
        var model = CreateCompleteModel();

        var result = OverviewViewModel.Map(model);

        Assert.Equal("123456", result.URN);
        Assert.Equal("Test School", result.SchoolName);
        Assert.True(result.IsKS2);
        Assert.True(result.IsKS4);
        Assert.False(result.IsKS5);
        Assert.Equal("Primary and Secondary", result.EducationPhase.Value);

        Assert.True(result.Address.IsAvailable);

        Assert.Equal(
            "Grove Lane, Handsworth, Birmingham, B21 9ET",
            result.Address.Value);

        Assert.False(string.IsNullOrWhiteSpace(result.Latitude));
        Assert.False(string.IsNullOrWhiteSpace(result.Longitude));

        Assert.True(result.AgeRange.IsAvailable);
        Assert.Equal("11 to 16", result.AgeRange.Value);
        Assert.True(result.NumberOfPupils.IsAvailable);
        Assert.Equal("1,234", result.NumberOfPupils.Value);
        Assert.Equal("ASD", result.SenTypes.Value);
        Assert.Equal("0114 123 4567", result.Telephone.Value);
        Assert.Equal("https://school.example", result.SchoolWebsite.Value);
        Assert.Equal( 52.1, result.Attainment8.Value.Value);
        Assert.Equal(43.4, result.Attainment8LA.Value.Value);
        Assert.Equal(45.2, result.Attainment8England.Value.Value);
        Assert.Equal(42.5, result.MoreThanOneForeignLanguage.Value.Value);

        AssertComparison(result.EnglishAndMathsGrade5, 61.2, 58.3, 59.4);
        AssertComparison(result.Destinations, 91.1, 89.2, 90.3);
        AssertComparison(result.ReadingWritingMathsExpected, 67.1, 65.2, 64.3);
        AssertComparison(result.ReadingWritingMathsHigher, 12.1, 11.2, 10.3);

        Assert.Equal(
            "http://reports.ofsted.gov.uk/inspection-reports/find-inspection-report/provider/ELS/123456",
            result.OfstedReportUrl);

        Assert.Equal(
            "just above grade 5",
            result.Attainment8Context.Value);
    }

    [Theory]
    [InlineData(null, "16")]
    [InlineData("", "16")]
    [InlineData(" ", "16")]
    [InlineData("11", null)]
    [InlineData("11", "")]
    [InlineData("11", " ")]
    public void Map_AgeRangeIsNotAvailable_WhenEitherAgeIsMissing(
        string? ageLow,
        string? ageHigh)
    {
        var model = CreateMinimalModel(
            ageRangeLow: ageLow ?? string.Empty,
            ageRangeHigh: ageHigh ?? string.Empty);

        var result = OverviewViewModel.Map(model);

        Assert.False(result.AgeRange.IsAvailable);
        Assert.True(result.AgeRange.IsNotAvailable);
    }

    [Theory]
    [InlineData("1234", "1,234", true)]
    [InlineData("12", "12", true)]
    [InlineData("unknown", "unknown", true)]
    [InlineData("", null, false)]
    [InlineData(" ", null, false)]
    public void Map_FormatsNumberOfPupils(
        string numberOfPupils,
        string? expected,
        bool isAvailable)
    {
        var model = CreateMinimalModel(numberOfPupils: numberOfPupils);

        var result = OverviewViewModel.Map(model);

        Assert.Equal(isAvailable, result.NumberOfPupils.IsAvailable);
        Assert.Equal(expected, result.NumberOfPupils.Value);
    }

    [Fact]
    public void Map_MapsNullSimpleFieldsToNotAvailable()
    {
        var model = CreateMinimalModel(
            senProvision: null,
            phone: string.Empty,
            website: string.Empty,
            attainment8: null,
            moreThanOneForeignLanguage: null);

        var result = OverviewViewModel.Map(model);

        Assert.True(result.SenTypes.IsNotAvailable);
        Assert.True(result.Telephone.IsNotAvailable);
        Assert.True(result.SchoolWebsite.IsNotAvailable);
        Assert.True(result.Attainment8.IsNotAvailable);
        Assert.True(result.MoreThanOneForeignLanguage.IsNotAvailable);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Map_ComparisonIsNull_WhenAnyComparisonValueIsMissing(int missingIndex)
    {
        CodedDouble? school = Coded(61.2);
        CodedDouble? la = Coded(58.3);
        CodedDouble? england = Coded(59.4);

        if (missingIndex == 0) school = null;
        if (missingIndex == 1) la = null;
        if (missingIndex == 2) england = null;

        var model = CreateMinimalModel(
            englishAndMathsGrade5Establishment: school,
            englishAndMathsGrade5LA: la,
            englishAndMathsGrade5England: england);

        var result = OverviewViewModel.Map(model);

        Assert.Null(result.EnglishAndMathsGrade5);
    }

    [Fact]
    public void Map_CodedValueWithoutNumericValue_IsStillMappedAsAvailableDisplayField()
    {
        var coded = new CodedDouble(null, "Not available", "x");
        var model = CreateMinimalModel(attainment8: coded);

        var result = OverviewViewModel.Map(model);

        Assert.True(result.Attainment8.IsAvailable);

        Assert.Null(result.Attainment8.Value.Value);
        Assert.Equal("Not available", result.Attainment8.Value.Reason);
    }

    [Fact]
    public void Map_AddressIsAvailable_WhenAddressExists()
    {
        var model = CreateMinimalModel(
            address: "Grove Lane, Handsworth, Birmingham, B21 9ET");

        var result = OverviewViewModel.Map(model);

        Assert.True(result.Address.IsAvailable);

        Assert.Equal(
            "Grove Lane, Handsworth, Birmingham, B21 9ET",
            result.Address.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Map_AddressIsNotAvailable_WhenAddressIsMissing(
        string address)
    {
        var model = CreateMinimalModel(
            address: address);

        var result = OverviewViewModel.Map(model);

        Assert.True(result.Address.IsNotAvailable);

        Assert.Equal(
            "Not available",
            result.Address.DisplayText());
    }

    [Fact]
    public void Map_ValidEastingAndNorthing_ProducesLatitudeAndLongitude()
    {
        var model = CreateMinimalModel(
            easting: "405900",
            northing: "289500");

        var result = OverviewViewModel.Map(model);

        Assert.False(
            string.IsNullOrWhiteSpace(result.Latitude));

        Assert.False(
            string.IsNullOrWhiteSpace(result.Longitude));
    }

    [Theory]
    [InlineData("", "")]
    [InlineData(" ", " ")]
    [InlineData("not-a-number", "289500")]
    [InlineData("405900", "not-a-number")]
    public void Map_InvalidLocationData_DoesNotProduceLatitudeOrLongitude(
        string easting,
        string northing)
    {
        var model = CreateMinimalModel(
            easting: easting,
            northing: northing);

        var result = OverviewViewModel.Map(model);

        Assert.True(
            string.IsNullOrWhiteSpace(result.Latitude));

        Assert.True(
            string.IsNullOrWhiteSpace(result.Longitude));
    }

    [Fact]
    public void Map_MissingSchoolDetails_AreMappedAsNotAvailable()
    {
        var model = CreateMinimalModel(
            ageRangeLow: "",
            ageRangeHigh: "",
            numberOfPupils: "",
            senProvision: null,
            phone: "",
            website: "",
            address: "");

        var result = OverviewViewModel.Map(model);

        Assert.True(result.AgeRange.IsNotAvailable);
        Assert.True(result.NumberOfPupils.IsNotAvailable);
        Assert.True(result.SenTypes.IsNotAvailable);
        Assert.True(result.Telephone.IsNotAvailable);
        Assert.True(result.SchoolWebsite.IsNotAvailable);
        Assert.True(result.Address.IsNotAvailable);

        Assert.Equal("Not available", result.AgeRange.DisplayText());
        Assert.Equal("Not available", result.NumberOfPupils.DisplayText());
        Assert.Equal("Not available", result.SenTypes.DisplayText());
        Assert.Equal("Not available", result.Telephone.DisplayText());
        Assert.Equal("Not available", result.SchoolWebsite.DisplayText());
        Assert.Equal("Not available", result.Address.DisplayText());
    }

    [Fact]
    public void Map_Attainment8_MapsAverageResultAndContext()
    {
        var model = CreateMinimalModel(
            attainment8: Coded(49.9));

        var result = OverviewViewModel.Map(model);

        Assert.True(result.Attainment8.IsAvailable);

        Assert.Equal(
            49.9,
            result.Attainment8.Value.Value);

        Assert.True(result.Attainment8Context.IsAvailable);

        Assert.Equal(
            "just below grade 5",
            result.Attainment8Context.Value);
    }

    [Fact]
    public void Map_MissingAttainment8_MapsResultAndContextAsNotAvailable()
    {
        var model = CreateMinimalModel(
            attainment8: null);

        var result = OverviewViewModel.Map(model);

        Assert.True(result.Attainment8.IsNotAvailable);

        Assert.True(result.Attainment8Context.IsNotAvailable);
        Assert.Null(result.Attainment8Context.Value);
    }

    [Fact]
    public void Map_Attainment8Comparison_MapsSchoolLAAndEngland()
    {
        var model = CreateMinimalModel(
            attainment8: Coded(49.9),
            attainment8LA: Coded(43.4),
            attainment8England: Coded(45.2));

        var result = OverviewViewModel.Map(model);

        Assert.Equal(
            49.9,
            result.Attainment8.Value.Value);

        Assert.Equal(
            43.4,
            result.Attainment8LA.Value.Value);

        Assert.Equal(
            45.2,
            result.Attainment8England.Value.Value);
    }

    [Fact]
    public void Map_MissingAttainment8ComparisonValues_MapAsNotAvailable()
    {
        var model = CreateMinimalModel(
            attainment8: null,
            attainment8LA: null,
            attainment8England: null);

        var result = OverviewViewModel.Map(model);

        Assert.True(result.Attainment8.IsNotAvailable);
        Assert.True(result.Attainment8LA.IsNotAvailable);
        Assert.True(result.Attainment8England.IsNotAvailable);
    }

    [Fact]
    public void Map_Ks2Bandings_MapsReadingWritingAndMathsInOrder()
    {
        var result = OverviewViewModel.Map(CreateCompleteModel());
        
        Assert.NotNull(result);
        Assert.NotNull(result.Ks2Bandings);

        Assert.Equal(3, result.Ks2Bandings.Count);

        Assert.Equal(["Reading", "Writing", "Maths"], result.Ks2Bandings.Select(b => b.Subject));
        Assert.Equal(["reading", "writing", "maths"], result.Ks2Bandings.Select(b => b.Id));

        Assert.Equal(ProgressBanding.AboveAverage, result.Ks2Bandings[0].Banding);
        Assert.Equal(ProgressBanding.Average, result.Ks2Bandings[1].Banding);
        Assert.Equal(ProgressBanding.BelowAverage, result.Ks2Bandings[2].Banding);
    }

    [Fact]
    public void Map_Ks2Bandings_FlagsOnlyNonSignificantSubjects()
    {
        var result = OverviewViewModel.Map(CreateCompleteModel());

        Assert.NotNull(result);
        Assert.NotNull(result.Ks2Bandings);

        Assert.False(result.Ks2Bandings[0]!.IsNotStatisticallySignificant);
        Assert.True(result.Ks2Bandings[1]!.IsNotStatisticallySignificant);
        Assert.False(result.Ks2Bandings[2]!.IsNotStatisticallySignificant);
    }

    [Fact]
    public void Map_Ks2Bandings_WhenNoKs2Data_ReturnsNotApplicableBandings()
    {
        var result = OverviewViewModel.Map(CreateMinimalModel());

        Assert.NotNull(result);
        Assert.NotNull(result.Ks2Bandings);

        Assert.Equal(3, result.Ks2Bandings.Count);
        Assert.All(result.Ks2Bandings, b =>
        {
            Assert.Null(b.Banding);
            Assert.False(b.IsNotStatisticallySignificant);
        });
        Assert.Null(result.Ks2SmallNumberOfPupilsWarning);
    }

    [Fact]
    public void Map_Ks2SmallNumberOfPupilsWarning_ListsNonSignificantSubjects()
    {
        var result = OverviewViewModel.Map(CreateCompleteModel());

        Assert.Equal("Writing", result.Ks2SmallNumberOfPupilsWarning);
    }

    [Fact]
    public void Map_Ks2SmallNumberOfPupilsWarning_JoinsMultipleSubjectsWithAnd()
    {
        var result = OverviewViewModel.Map(CreateModelWithSignificance("0", "0", "0"));

        Assert.Equal("Reading, writing and maths", result.Ks2SmallNumberOfPupilsWarning);
    }

    [Fact]
    public void Map_Ks2SmallNumberOfPupilsWarning_IsNull_WhenAllSignificant()
    {
        var result = OverviewViewModel.Map(CreateModelWithSignificance("1", "1", "1"));

        Assert.Null(result.Ks2SmallNumberOfPupilsWarning);
    }

    private static OverviewModel CreateModelWithSignificance(string reading, string writing, string maths) =>
        new()
        {
            Urn = "123456",
            SchoolName = "Test School",
            ReadingProgressBanding = CodedText("3"),
            WritingProgressBanding = CodedText("3"),
            MathsProgressBanding = CodedText("3"),
            ReadingProgressSignificance = CodedText(reading),
            WritingProgressSignificance = CodedText(writing),
            MathsProgressSignificance = CodedText(maths)
        };

    private static CodedString CodedText(string value) => new(value, string.Empty, value);

    private static OverviewModel CreateCompleteModel() => new()
    {
        Urn = "123456",
        SchoolName = "Test School",
        AgeRangeLow = "11",
        AgeRangeHigh = "16",
        NumberOfPupils = "1234",
        SenProvision = "ASD",
        Phone = "0114 123 4567",
        Website = "https://school.example",
        IsKS2 = true,
        IsKS4 = true,
        IsKS5 = false,
        Address = "Grove Lane, Handsworth, Birmingham, B21 9ET",
        Easting = "405900",
        Northing = "289500",
        Attainment8 = Coded(52.1),
        Attainment8LA = Coded(43.4),
        Attainment8England = Coded(45.2),
        MoreThanOneForeignLanguage = Coded(42.5),
        EnglishAndMathsGrade5Establishment = Coded(61.2),
        EnglishAndMathsGrade5LA = Coded(58.3),
        EnglishAndMathsGrade5England = Coded(59.4),
        DestinationsEstablishment = Coded(91.1),
        DestinationsLA = Coded(89.2),
        DestinationsEngland = Coded(90.3),
        ReadingWritingMathsExpectedEstablishment = Coded(67.1),
        ReadingWritingMathsExpectedLA = Coded(65.2),
        ReadingWritingMathsExpectedEngland = Coded(64.3),
        ReadingWritingMathsHigherEstablishment = Coded(12.1),
        ReadingWritingMathsHigherLA = Coded(11.2),
        ReadingWritingMathsHigherEngland = Coded(10.3),
        ReadingProgressBanding = CodedText("2"),
        WritingProgressBanding = CodedText("3"),
        MathsProgressBanding = CodedText("4"),
        ReadingProgressSignificance = CodedText("1"),
        WritingProgressSignificance = CodedText("0"),
        MathsProgressSignificance = CodedText("1")
    };

    private static OverviewModel CreateMinimalModel(
        string ageRangeLow = "",
        string ageRangeHigh = "",
        string numberOfPupils = "",
        string? senProvision = null,
        string phone = "",
        string website = "",
        string address = "",
        string easting = "",
        string northing = "",
        CodedDouble? attainment8 = null,
        CodedDouble? attainment8LA = null,
        CodedDouble? attainment8England = null,
        CodedDouble? moreThanOneForeignLanguage = null,
        CodedDouble? englishAndMathsGrade5Establishment = null,
        CodedDouble? englishAndMathsGrade5LA = null,
        CodedDouble? englishAndMathsGrade5England = null) => new()
        {
            Urn = "123456",
            SchoolName = "Test School",

            AgeRangeLow = ageRangeLow,
            AgeRangeHigh = ageRangeHigh,
            NumberOfPupils = numberOfPupils,
            SenProvision = senProvision,
            Phone = phone,
            Website = website,
            Address = address,
            Easting = easting,
            Northing = northing,

            Attainment8 = attainment8,
            Attainment8LA = attainment8LA,
            Attainment8England = attainment8England,
            MoreThanOneForeignLanguage = moreThanOneForeignLanguage,

            EnglishAndMathsGrade5Establishment =
            englishAndMathsGrade5Establishment,

            EnglishAndMathsGrade5LA =
            englishAndMathsGrade5LA,

            EnglishAndMathsGrade5England =
            englishAndMathsGrade5England
        };

    private static CodedDouble Coded(double value) =>
        new(value, string.Empty, value.ToString(System.Globalization.CultureInfo.InvariantCulture));

    private static void AssertComparison(
        SAPPub.Web.Areas.Profiles.ViewModels.SimpleCodedDoubleTableViewModel? comparison,
        double school,
        double la,
        double england)
    {
        Assert.NotNull(comparison);
        Assert.Equal(school, comparison.SchoolOrCollege.Value.Value);
        Assert.Equal(la, comparison.LocalAuthority.Value.Value);
        Assert.Equal(england, comparison.England.Value.Value);
    }
}
