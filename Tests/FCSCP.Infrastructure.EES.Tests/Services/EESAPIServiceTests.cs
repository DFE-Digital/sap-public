using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities;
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
        public async Task GetData_WithIds_WhenNoModelMapping_ThrowsNotSupportedException()
        {
            var client = new TestEesClient();
            var service = new EESAPIService(client);

            await Assert.ThrowsAsync<NotSupportedException>(() =>
                service.GetData<TestModel>(["100001", "100002"]));

            Assert.Equal(0, client.GetDataQueryCallCount);
        }

        [Fact]
        public async Task GetData_WithDelimitedId_WhenNoModelMapping_ThrowsNotSupportedException()
        {
            var client = new TestEesClient();
            var service = new EESAPIService(client);

            await Assert.ThrowsAsync<NotSupportedException>(() =>
                service.GetData<TestModel>("100001, 100002"));

            Assert.Equal(0, client.GetDataQueryCallCount);
        }

        private sealed class TestModel
        {
            public string Id { get; set; } = string.Empty;
        }

        private sealed class TestEesClient : IEESClient
        {
            public EESMetadataModel MetadataToReturn { get; set; } = new();

            public int GetDataQueryCallCount { get; private set; }
            public int GetMetadataCallCount { get; private set; }

            public Guid LastMetadataDataSetId { get; private set; }
            public string LastMetadataDataSetVersion { get; private set; } = string.Empty;

            public Task<EESResponseModel> GetDataQuery(Guid dataSetId, string dataSetVersion, EESRequestModel requestModel, CancellationToken cancellationToken = default)
            {
                GetDataQueryCallCount++;
                return Task.FromResult(new EESResponseModel());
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
