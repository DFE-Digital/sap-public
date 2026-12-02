using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Helpers;
using FCSCP.Infrastructure.EES.Interfaces;
using FCSCP.Infrastructure.EES.Services;

namespace FCSCP.Infrastructure.EES.Tests.Services
{
    public class EESAPIServiceTests
    {
        [Fact]
        public async Task GetMetadataModel_WhenMappingExists_CallsClientWithMappedValues()
        {
            var expected = new EESMetadataModel
            {
                Filters = [new EESMetadataFilter { Id = "phase", Label = "Phase" }]
            };

            var client = new TestEesClient { MetadataToReturn = expected };
            var service = new EESAPIService(client);

            var result = await service.GetMetadataModel(EESMappingType.KS4PerformanceEstablishment);
            var mapping = EESMapping.GetMapping(EESMappingType.KS4PerformanceEstablishment)!;

            Assert.Same(expected, result);
            Assert.Equal(1, client.GetMetadataCallCount);
            Assert.Equal(mapping.PublicationId, client.LastMetadataDataSetId);
            Assert.Equal(mapping.CurrentMajorVersion, client.LastMetadataDataSetVersion);
        }

        [Fact]
        public async Task GetMetadataModel_WhenMappingMissing_ThrowsArgumentException()
        {
            var client = new TestEesClient();
            var service = new EESAPIService(client);

            var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
                service.GetMetadataModel(EESMappingType.KS4PerformanceLocalAuthority));

            Assert.Contains("No mapping found", exception.Message);
            Assert.Equal(0, client.GetMetadataCallCount);
        }

        [Fact]
        public async Task GetData_WithIds_WhenDependenciesInjected_MapsResponseAndLookupId()
        {
            var mapping = new EESMapping
            {
                EESMapId = EESMappingType.KS4PerformanceEstablishment,
                PublicationId = Guid.NewGuid(),
                Name = "Test",
                CurrentMajorVersion = "2.*",
                AutoClassName = "TestModel",
                AutoClassRoot = "Test",
                URL = "https://example.test",
                FilterIdType = EESConstants.FilterSchool,
            };

            var client = new TestEesClient
            {
                DataToReturn = new EESResponseModel
                {
                    Results =
                    [
                        new EESResponseResult
                        {
                            TimePeriod = new EESRequestTimePeriod { Period = "2024/2025", Code = EESConstants.YearIdentifier },
                            Locations = new Dictionary<string, string> { [EESConstants.FilterSchool] = "100001" },
                            Values = new Dictionary<string, string> { ["progress8"] = "0.45" }
                        }
                    ]
                }
            };

            var lookup = new StubLookupService();
            lookup.ById[EESTransformations.NormalizeToken("100001")] = new EESIdLookupItem { Key = "100001", Value = "ABC123" };
            var service = new EESAPIService(
                client,
                _ => EESMappingType.KS4PerformanceEstablishment,
                _ => mapping,
                _ => lookup);

            var results = (await service.GetData<TestModel>(["100001"]))
                .ToList();

            Assert.Single(results);
            var model = results[0];
            Assert.Equal("0.45", model.Score);
            Assert.Equal("ABC123", model.Id);

            Assert.Equal(1, client.GetDataQueryCallCount);
            Assert.Equal(mapping.PublicationId, client.LastDataSetId);
            Assert.Equal(mapping.CurrentMajorVersion, client.LastDataSetVersion);
            Assert.NotNull(client.LastRequestModel?.Indicators);
            Assert.Contains("progress8", client.LastRequestModel!.Indicators!);
            Assert.Equal(EESConstants.FilterSchool, client.LastRequestModel.Criteria!.CriteriaAnd![0].GeographicLevels!.Equal);
        }

        [Fact]
        public async Task GetData_WithIds_WhenMappingResolverReturnsNull_ThrowsArgumentException()
        {
            var client = new TestEesClient();
            var service = new EESAPIService(
                client,
                _ => EESMappingType.KS4PerformanceEstablishment,
                _ => null,
                _ => new StubLookupService());

            var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
                service.GetData<TestModel>(["100001", "100002"]));

            Assert.Contains("No mapping found", exception.Message);
            Assert.Equal(0, client.GetDataQueryCallCount);
        }

        [Fact]
        public async Task GetData_WithDelimitedId_ReturnsFirstResult()
        {
            var mapping = new EESMapping
            {
                EESMapId = EESMappingType.KS4PerformanceEstablishment,
                PublicationId = Guid.NewGuid(),
                Name = "Test",
                CurrentMajorVersion = "2.*",
                AutoClassName = "TestModel",
                AutoClassRoot = "Test",
                URL = "https://example.test",
                FilterIdType = EESConstants.FilterSchool,
            };

            var client = new TestEesClient
            {
                DataToReturn = new EESResponseModel
                {
                    Results =
                    [
                        new EESResponseResult
                        {
                            TimePeriod = new EESRequestTimePeriod { Period = "2024/2025", Code = EESConstants.YearIdentifier },
                            Locations = new Dictionary<string, string> { [EESConstants.FilterSchool] = "100001" },
                            Values = new Dictionary<string, string> { ["progress8"] = "0.45" }
                        }
                    ]
                }
            };

            var service = new EESAPIService(
                client,
                _ => EESMappingType.KS4PerformanceEstablishment,
                _ => mapping,
                _ => new StubLookupService());

            var result = await service.GetData<TestModel>("100001, 100002");

            Assert.Equal("0.45", result.Score);
            Assert.Equal("100001", result.Id);
            Assert.Equal(1, client.GetDataQueryCallCount);
        }

        [Fact]
        public async Task GetData_WithDelimitedId_WhenNoRows_ReturnsNewModel()
        {
            var mapping = new EESMapping
            {
                EESMapId = EESMappingType.KS4PerformanceEstablishment,
                PublicationId = Guid.NewGuid(),
                Name = "Test",
                CurrentMajorVersion = "2.*",
                AutoClassName = "TestModel",
                AutoClassRoot = "Test",
                URL = "https://example.test",
                FilterIdType = EESConstants.FilterSchool,
            };

            var client = new TestEesClient { DataToReturn = new EESResponseModel { Results = [] } };
            var service = new EESAPIService(
                client,
                _ => EESMappingType.KS4PerformanceEstablishment,
                _ => mapping,
                _ => new StubLookupService());

            var result = await service.GetData<TestModel>("100001");

            Assert.NotNull(result);
            Assert.Equal(string.Empty, result.Id);
            Assert.Equal(string.Empty, result.Score);
            Assert.Equal(1, client.GetDataQueryCallCount);
        }

        private sealed class TestModel
        {
            public string Id { get; set; } = string.Empty;

            [EESInput("progress8", "2024/2025")]
            public string Score { get; set; } = string.Empty;
        }

        private sealed class TestEesClient : IEESClientRepository
        {
            public EESMetadataModel MetadataToReturn { get; set; } = new();
            public EESResponseModel DataToReturn { get; set; } = new();

            public int GetDataQueryCallCount { get; private set; }
            public int GetMetadataCallCount { get; private set; }

            public Guid LastMetadataDataSetId { get; private set; }
            public string LastMetadataDataSetVersion { get; private set; } = string.Empty;

            public Guid LastDataSetId { get; private set; }
            public string LastDataSetVersion { get; private set; } = string.Empty;
            public EESRequestModel? LastRequestModel { get; private set; }

            public Task<EESResponseModel> GetDataQuery(Guid dataSetId, string dataSetVersion, EESRequestModel requestModel, CancellationToken cancellationToken = default)
            {
                GetDataQueryCallCount++;
                LastDataSetId = dataSetId;
                LastDataSetVersion = dataSetVersion;
                LastRequestModel = requestModel;
                return Task.FromResult(DataToReturn);
            }

            public Task<EESMetadataModel> GetMetadata(Guid dataSetId, string dataSetVersion, CancellationToken cancellationToken = default)
            {
                GetMetadataCallCount++;
                LastMetadataDataSetId = dataSetId;
                LastMetadataDataSetVersion = dataSetVersion;
                return Task.FromResult(MetadataToReturn);
            }
        }

        private sealed class StubLookupService : IEESIdLookupService
        {
            public Dictionary<string, EESIdLookupItem> ById { get; } = new(StringComparer.OrdinalIgnoreCase);

            public bool TryGetById(string id, out EESIdLookupItem? match)
            {
                return ById.TryGetValue(EESTransformations.NormalizeToken(id), out match);
            }

            public bool TryGetByCode(string code, out EESIdLookupItem? match)
            {
                match = null;
                return false;
            }

            public bool TryGetByIdOrCode(string idOrCode, out EESIdLookupItem? match)
            {
                return TryGetById(idOrCode, out match);
            }

            public string? GetConstituentPart(string idOrCode)
            {
                return null;
            }
        }
    }
}
