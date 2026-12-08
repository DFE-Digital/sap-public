using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Helpers;

namespace FCSCP.Infrastructure.EES.Tests.Services
{
    public class EESTransformationsTests
    {
        [Fact]
        public void ParseResponseValues_WhenResponseNull_ReturnsEmpty()
        {
            var mapping = CreateMapping(EESConstants.FilterSchool);

            var result = EESTransformations.ParseResponseValues(mapping, null).ToList();

            Assert.Empty(result);
        }

        [Fact]
        public void ParseResponseValues_WhenRowsContainNullValuesOrBlankIndicator_SkipsInvalidEntries()
        {
            var mapping = CreateMapping(EESConstants.FilterSchool);
            var response = new EESResponseModel
            {
                Results =
                [
                    new EESResponseResult(),
                    new EESResponseResult
                    {
                        Locations = new Dictionary<string, string> { [EESConstants.FilterSchool] = "123" },
                        Values = new Dictionary<string, string> { ["   "] = "1" }
                    }
                ]
            };

            var result = EESTransformations.ParseResponseValues(mapping, response).ToList();

            Assert.Empty(result);
        }

        [Fact]
        public void ParseResponseValues_WhenResponseHasRows_ReturnsFlattenedValues()
        {
            var mapping = CreateMapping(EESConstants.FilterSchool);
            var response = new EESResponseModel
            {
                Results =
                [
                    new EESResponseResult
                    {
                        TimePeriod = new EESRequestTimePeriod { Period = " 2024/2025 " },
                        Locations = new Dictionary<string, string> { [EESConstants.FilterSchool] = " 123456 " },
                        Filters = new Dictionary<string, string> { ["phase"] = " Secondary " },
                        Values = new Dictionary<string, string>
                        {
                            [" progress8 "] = " 0.45 "
                        }
                    }
                ]
            };

            var result = EESTransformations.ParseResponseValues(mapping, response).ToList();

            Assert.Single(result);
            var value = result[0];
            Assert.Equal("progress8", value.IndicatorId);
            Assert.Equal("0.45", value.Value);
            Assert.Equal("2024/2025", value.TimePeriod);
            Assert.Equal("123456", value.Id);
            Assert.Contains("Secondary", value.Filters);
        }

        [Fact]
        public void GetCriteriaTokens_NormalizesAndDeduplicatesValues()
        {
            var row = new EESResponseResult
            {
                Filters = new Dictionary<string, string>
                {
                    ["f1"] = " Primary ",
                    ["f2"] = "primary"
                },
                Locations = new Dictionary<string, string>
                {
                    ["l1"] = " 001 "
                }
            };

            var result = EESTransformations.GetCriteriaTokens(row);

            Assert.Equal(2, result.Length);
            Assert.Contains("Primary", result);
            Assert.Contains("001", result);
        }

        [Fact]
        public void GetLocationId_CoversNullMissingAndPresentBranches()
        {
            var noLocations = EESTransformations.GetLocationId("school", new EESResponseResult { Locations = null });
            var missingKey = EESTransformations.GetLocationId("school", new EESResponseResult
            {
                Locations = new Dictionary<string, string> { ["la"] = "201" }
            });
            var presentKey = EESTransformations.GetLocationId("school", new EESResponseResult
            {
                Locations = new Dictionary<string, string> { ["school"] = "100001" }
            });

            Assert.Equal(string.Empty, noLocations);
            Assert.Equal(string.Empty, missingKey);
            Assert.Equal("100001", presentKey);
        }

        [Fact]
        public void FormatLocations_BuildsExpectedShapeForSupportedTypes()
        {
            var school = EESTransformations.FormatLocations(CreateMapping(EESConstants.FilterSchool), ["100001", "100002"]);
            Assert.NotNull(school.In);
            Assert.Equal(["100001", "100002"], school.In!.Select(x => x.LocalAuthorityEstablishmentCode));
            Assert.All(school.In!, x => Assert.Equal(EESConstants.FilterSchool, x.Level));

            var la = EESTransformations.FormatLocations(CreateMapping(EESConstants.FilterLocalAuthority), ["201", "202"]);
            Assert.NotNull(la.In);
            Assert.Equal(["201", "202"], la.In!.Select(x => x.OldLocalAuthorityCode));
            Assert.All(la.In!, x => Assert.Equal(EESConstants.FilterLocalAuthority, x.Level));

            var national = EESTransformations.FormatLocations(CreateMapping(EESConstants.FilterNational), ["ignored"]);
            Assert.NotNull(national.Equal);
            Assert.Equal(EESConstants.NationalLocationCode, national.Equal!.Code);
            Assert.Equal(EESConstants.NationalLocationLevel, national.Equal.Level);
        }

        [Fact]
        public void FormatLocations_WhenFilterTypeUnsupported_Throws()
        {
            var mapping = CreateMapping("UNKNOWN");

            Assert.Throws<InvalidOperationException>(() => EESTransformations.FormatLocations(mapping, ["1"]));
        }

        [Fact]
        public void FormatLocation_BuildsExpectedShapeForSupportedTypes()
        {
            var school = EESTransformations.FormatLocation(CreateMapping(EESConstants.FilterSchool), "100001");
            Assert.NotNull(school.Equal);
            Assert.Equal("100001", school.Equal!.LocalAuthorityEstablishmentCode);
            Assert.Equal(EESConstants.FilterSchool, school.Equal.Level);

            var la = EESTransformations.FormatLocation(CreateMapping(EESConstants.FilterLocalAuthority), "201");
            Assert.NotNull(la.Equal);
            Assert.Equal("201", la.Equal!.OldLocalAuthorityCode);
            Assert.Equal(EESConstants.FilterLocalAuthority, la.Equal.Level);

            var national = EESTransformations.FormatLocation(CreateMapping(EESConstants.FilterNational), "ignored");
            Assert.NotNull(national.Equal);
            Assert.Equal(EESConstants.NationalLocationCode, national.Equal!.Code);
            Assert.Equal(EESConstants.NationalLocationLevel, national.Equal.Level);
        }

        [Fact]
        public void FormatLocation_WhenFilterTypeUnsupported_Throws()
        {
            var mapping = CreateMapping("UNKNOWN");

            Assert.Throws<InvalidOperationException>(() => EESTransformations.FormatLocation(mapping, "1"));
        }

        [Fact]
        public void GetInputMap_And_ApplyFromEes_MapsMatchingValuesToProperties()
        {
            var rows = new List<EESResultValue>
            {
                new("ind1", "95", "2024", "A-1", "primary"),
                new("ind2", "80", "2024", "A-1", "boys"),
                new("ind1", "10", "2024", "B-1", "primary")
            };

            var target = new TestOutputModel();

            var mapped = EESTransformations.ApplyFromEes(target, rows, id: "A-1");
            var inputMap = EESTransformations.GetInputMap<TestOutputModel>().ToList();

            Assert.Same(target, mapped);
            Assert.Equal("95", mapped.Score);
            Assert.Equal("80", mapped.Attendance);
            Assert.Equal(2, inputMap.Count);
            Assert.Contains(inputMap, x => x.PropertyName == nameof(TestOutputModel.Score) && x.IndicatorId == "ind1");
            Assert.Contains(inputMap, x => x.PropertyName == nameof(TestOutputModel.Attendance) && x.IndicatorId == "ind2");
        }

        [Fact]
        public void ApplyFromEes_WhenNoMatchOrEmptyRows_LeavesTargetUnchanged()
        {
            var target = new TestOutputModel();

            var unchangedByEmpty = EESTransformations.ApplyFromEes(target, []);
            var unchangedByNoMatch = EESTransformations.ApplyFromEes(target,
            [
                new EESResultValue("other", "10", "2024", "A-1", "primary")
            ]);

            Assert.Same(target, unchangedByEmpty);
            Assert.Same(target, unchangedByNoMatch);
            Assert.Equal(string.Empty, target.Score);
            Assert.Equal(string.Empty, target.Attendance);
        }

        [Fact]
        public void ApplyFromEes_WhenMatchValueNull_SetsEmptyString()
        {
            var target = new TestOutputModel();
            var rows = new[]
            {
                new EESResultValue("ind1", null!, "2024", "A-1", "primary")
            };

            var result = EESTransformations.ApplyFromEes(target, rows);

            Assert.Equal(string.Empty, result.Score);
        }

        [Fact]
        public void ApplyFromEes_WhenTargetNull_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => EESTransformations.ApplyFromEes<TestOutputModel>(null!, []));
        }

        [Fact]
        public void ContainsAllFilters_And_NormalizeToken_WorkAsExpected()
        {
            var hasAll = EESTransformations.ContainsAllFilters([" primary ", "boys"], ["primary"]);
            var missing = EESTransformations.ContainsAllFilters(["primary"], ["girls"]);
            var noRequiredFilters = EESTransformations.ContainsAllFilters(["primary"], []);
            var normalized = EESTransformations.NormalizeToken("  value  ");
            var normalizedEmpty = EESTransformations.NormalizeToken("  ");

            Assert.True(hasAll);
            Assert.False(missing);
            Assert.True(noRequiredFilters);
            Assert.Equal("value", normalized);
            Assert.Equal(string.Empty, normalizedEmpty);
        }

        private static EESMapping CreateMapping(string filterIdType)
        {
            return new EESMapping
            {
                EESMapId = EESMappingType.KS4PerformanceEstablishment,
                PublicationId = Guid.NewGuid(),
                Name = "test",
                CurrentMajorVersion = "1.*",
                AutoClassName = "AutoClass",
                AutoClassRoot = "AutoRoot",
                URL = "https://example.test",
                FilterIdType = filterIdType
            };
        }

        private sealed class TestOutputModel
        {
            [EESInput("ind1", "2024", "primary")]
            public string Score { get; set; } = string.Empty;

            [EESInput("ind2", "2024", "boys")]
            public string Attendance { get; set; } = string.Empty;
        }
    }
}
