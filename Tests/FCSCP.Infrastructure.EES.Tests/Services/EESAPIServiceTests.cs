using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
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
                service.GetMetadataModel(EESMappingType.KS2InformationEngland));

            Assert.Contains("No mapping found", exception.Message);
            Assert.Equal(0, client.GetMetadataCallCount);
        }

        [Fact]
        public async Task GetData_WhenResponseContainsMatchingIndicator_MapsModelAndBuildsExpectedRequest()
        {
            var mapping = CreateSchoolMapping();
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
                            Filters = new Dictionary<string, string> { ["phase"] = "phaseA" },
                            Values = new Dictionary<string, string> { ["progress8"] = "0.45" }
                        }
                    ]
                }
            };

            var service = new EESAPIService(
                client,
                _ => EESMappingType.KS4PerformanceEstablishment,
                _ => mapping,
                _ => throw new InvalidOperationException("lookup should not be used by current implementation"));

            var result = await service.GetData<TestModel>("100001");

            Assert.Equal("0.45", result.Score);
            Assert.Equal(string.Empty, result.Id);

            Assert.Equal(1, client.GetDataQueryCallCount);
            Assert.Equal(mapping.PublicationId, client.LastDataSetId);
            Assert.Equal(mapping.CurrentMajorVersion, client.LastDataSetVersion);

            var request = client.LastRequestModel;
            Assert.NotNull(request);
            Assert.NotNull(request!.Indicators);
            Assert.Contains("progress8", request.Indicators!);
            Assert.Equal(EESConstants.FilterSchool, request.Criteria!.CriteriaAnd![0].GeographicLevels!.Equal);
            Assert.Equal("100001", request.Criteria.CriteriaAnd[0].Locations!.Equal!.LocalAuthorityEstablishmentCode);
        }

        [Fact]
        public async Task GetData_WhenMappingResolverReturnsNull_ThrowsArgumentException()
        {
            var client = new TestEesClient();
            var service = new EESAPIService(
                client,
                _ => EESMappingType.KS4PerformanceEstablishment,
                _ => null,
                _ => throw new InvalidOperationException());

            var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
                service.GetData<TestModel>("100001"));

            Assert.Contains("No mapping found", exception.Message);
            Assert.Equal(0, client.GetDataQueryCallCount);
        }

        [Fact]
        public async Task GetData_WhenNoRows_ReturnsNewModel()
        {
            var mapping = CreateSchoolMapping();
            var client = new TestEesClient { DataToReturn = new EESResponseModel { Results = [] } };
            var service = new EESAPIService(
                client,
                _ => EESMappingType.KS4PerformanceEstablishment,
                _ => mapping,
                _ => throw new InvalidOperationException());

            var result = await service.GetData<TestModel>("100001");

            Assert.NotNull(result);
            Assert.Equal(string.Empty, result.Id);
            Assert.Equal(string.Empty, result.Score);
            Assert.Equal(1, client.GetDataQueryCallCount);
        }

        [Fact]
        public async Task GetDataSlim_WhenNoOverrideFilter_UsesModelDerivedFilters()
        {
            var mapping = CreateSchoolMapping();
            var expected = new EESResponseModel { Results = [] };
            var client = new TestEesClient { DataToReturn = expected };
            var service = new EESAPIService(
                client,
                _ => EESMappingType.KS4PerformanceEstablishment,
                _ => mapping,
                _ => throw new InvalidOperationException());

            var result = await service.GetDataSlim<TestModel>("100001");

            Assert.Same(expected, result);
            Assert.Equal(1, client.GetDataQueryCallCount);
            var requestFilter = client.LastRequestModel!.Criteria!.CriteriaAnd![0].Filters;
            Assert.NotNull(requestFilter);
            Assert.NotNull(requestFilter!.In);
            Assert.Contains("phaseA", requestFilter.In!);
        }

        [Fact]
        public async Task GetDataSlim_WhenOverrideFilterProvided_UsesOverrideFilter()
        {
            var mapping = CreateSchoolMapping();
            var overrideFilter = new EESRequestFilter { In = ["override-phase"] };
            var client = new TestEesClient { DataToReturn = new EESResponseModel() };
            var service = new EESAPIService(
                client,
                _ => EESMappingType.KS4PerformanceEstablishment,
                _ => mapping,
                _ => throw new InvalidOperationException());

            await service.GetDataSlim<TestModel>("100001", overrideFilter);

            Assert.Same(overrideFilter, client.LastRequestModel!.Criteria!.CriteriaAnd![0].Filters);
        }

        [Fact]
        public async Task GetDataSlim_WhenMappingResolverReturnsNull_ThrowsArgumentException()
        {
            var client = new TestEesClient();
            var service = new EESAPIService(
                client,
                _ => EESMappingType.KS4PerformanceEstablishment,
                _ => null,
                _ => throw new InvalidOperationException());

            var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
                service.GetDataSlim<TestModel>("100001"));

            Assert.Contains("No mapping found", exception.Message);
            Assert.Equal(0, client.GetDataQueryCallCount);
        }

        private static EESMapping CreateSchoolMapping()
        {
            return new EESMapping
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
        }

        private sealed class TestModel
        {
            public string Id { get; set; } = string.Empty;

            [EESInput("progress8", "2024/2025", "phaseA")]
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
    }
}
