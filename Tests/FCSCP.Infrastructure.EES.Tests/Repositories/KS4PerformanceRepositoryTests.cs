using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.DTOs;
using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Helpers;
using FCSCP.Infrastructure.EES.Interfaces;
using FCSCP.Infrastructure.EES.Repositories;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging.Abstractions;
using SAPPub.Core.Entities.KS4.Performance;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.ServiceModels;
using SAPPub.Infrastructure.Mapping.ValueCodes;

namespace FCSCP.Infrastructure.EES.Tests.Repositories
{
    public class KS4PerformanceRepositoryTests
    {
        [Fact]
        public async Task GetEnglandPerformanceAsync_ReturnsMappedResult_AndUsesCache()
        {
            var ees = new TestEesApiService
            {
                EnglandPerformance = new KS4EnglandPerformanceDTO
                {
                    Id = "eng",
                    Attainment8_Tot_Eng_Current_Num_Coded = "48.2"
                },
                EnglandSen = new KS4EnglandInformationSENDTO
                {
                    PupSEN_Tot_Eng_Current_Pct_Coded = "14.5"
                }
            };

            var fileHelper = new TestFileHelper
            {
                BandingRows =
                [
                    new BandingInformation
                    {
                        TimePeriod = "202425",
                        ProgressBanding = "Well Above Average",
                        Percentage = "10.5",
                        Description = "High"
                    }
                ]
            };

            var sut = CreateSut(ees, new TestEstablishmentService("2011001"), fileHelper);

            var first = await sut.GetEnglandPerformanceAsync(TestContext.Current.CancellationToken);
            var second = await sut.GetEnglandPerformanceAsync(TestContext.Current.CancellationToken);

            Assert.Equal(48.2, first.Attainment8_Tot_Eng_Current_Num);
            Assert.Equal(14.5, first.PupSEN_Tot_Eng_Current_Pct_Coded.Value);
            Assert.Same(first, second);
            Assert.Equal(1, ees.GetEnglandPerformanceCalls);
            Assert.Equal(1, ees.GetEnglandSenCalls);
        }

        [Fact]
        public async Task GetEstablishmentPerformanceAsync_UsesLaEstabAndReturnsMappedResult()
        {
            var ees = new TestEesApiService
            {
                EstablishmentPerformance = new KS4EstablishmentPerformanceDTO
                {
                    Id = "present",
                    Attainment8_Tot_Est_Current_Num_Coded = "52.3"
                }
            };

            var fileHelper = new TestFileHelper
            {
                EstablishmentRows =
                [
                    new KS4EstablishmentInformationDTO
                    {
                        LAESTAB = "2011001",
                        TimePeriod = "202526",
                        Prog8_Banding_Est_Current = "A"
                    }
                ]
            };

            var estService = new TestEstablishmentService("2011001");
            var sut = CreateSut(ees, estService, fileHelper);

            var result = await sut.GetEstablishmentPerformanceAsync("100001", TestContext.Current.CancellationToken);

            Assert.Equal("100001", result.Id);
            Assert.Equal(52.3, result.Attainment8_Tot_Est_Current_Num);
            Assert.Equal("A", result.Prog8_Banding_Est_Current);
            Assert.Equal("2011001", ees.LastRequestedId);
            Assert.Equal(1, estService.CallCount);
        }

        [Fact]
        public async Task GetLAPerformanceAsync_ReturnsMappedResult_AndUsesCache()
        {
            var ees = new TestEesApiService
            {
                LaPerformance = new KS4LAPerformanceDTO
                {
                    Id = "la",
                    Attainment8_Tot_LA_Current_Num_Coded = "49.9",
                    Attainment8_Tot_LA_Previous_Num_Coded = "z"
                }
            };

            var sut = CreateSut(ees, new TestEstablishmentService("2011001"), new TestFileHelper());

            var first = await sut.GetLAPerformanceAsync("201", TestContext.Current.CancellationToken);
            var second = await sut.GetLAPerformanceAsync("201", TestContext.Current.CancellationToken);

            Assert.Equal(49.9, first.Attainment8_Tot_LA_Current_Num);
            Assert.Equal("Not applicable", first.Attainment8_Tot_LA_Previous_Num_Reason);
            Assert.Same(first, second);
            Assert.Equal(1, ees.GetLaPerformanceCalls);
        }

        [Fact]
        public async Task GetEstablishmentsPerformanceAsync_FiltersInvalidAndDuplicateUrns()
        {
            var ees = new TestEesApiService
            {
                EstablishmentPerformance = new KS4EstablishmentPerformanceDTO { Id = "present" }
            };

            var fileHelper = new TestFileHelper
            {
                EstablishmentRows =
                [
                    new KS4EstablishmentInformationDTO
                    {
                        LAESTAB = "2011001",
                        TimePeriod = "202526",
                        Prog8_Banding_Est_Current = "A"
                    }
                ]
            };

            var estService = new TestEstablishmentService("2011001");
            var sut = CreateSut(ees, estService, fileHelper);

            var results = (await sut.GetEstablishmentsPerformanceAsync(["100001", "100001", " ", null!], TestContext.Current.CancellationToken)).ToList();

            Assert.Single(results);
            Assert.Equal(1, estService.CallCount);
            Assert.Equal(1, ees.GetEstablishmentPerformanceCalls);
        }

        private static KS4PerformanceRepository CreateSut(
            TestEesApiService ees,
            TestEstablishmentService establishmentService,
            TestFileHelper fileHelper)
        {
            var parser = new CodedLightweightParser(new ReasonCodeLookup(new Dictionary<string, string>
            {
                ["z"] = "Not applicable"
            }));

            return new KS4PerformanceRepository(
                ees,
                NullLogger<KS4PerformanceRepository>.Instance,
                parser,
                establishmentService,
                fileHelper,
                new TestHybridCache());
        }

        private sealed class TestEesApiService : IEESAPIService
        {
            public KS4EnglandPerformanceDTO EnglandPerformance { get; set; } = new();
            public KS4EnglandInformationSENDTO EnglandSen { get; set; } = new();
            public KS4EstablishmentPerformanceDTO EstablishmentPerformance { get; set; } = new();
            public KS4LAPerformanceDTO LaPerformance { get; set; } = new();

            public int GetEnglandPerformanceCalls { get; private set; }
            public int GetEnglandSenCalls { get; private set; }
            public int GetEstablishmentPerformanceCalls { get; private set; }
            public int GetLaPerformanceCalls { get; private set; }
            public string LastRequestedId { get; private set; } = string.Empty;

            public Task<T> GetData<T>(string id, CancellationToken ct = default) where T : class, new()
            {
                LastRequestedId = id;

                if (typeof(T) == typeof(KS4EnglandPerformanceDTO))
                {
                    GetEnglandPerformanceCalls++;
                    return Task.FromResult((T)(object)EnglandPerformance);
                }

                if (typeof(T) == typeof(KS4EnglandInformationSENDTO))
                {
                    GetEnglandSenCalls++;
                    return Task.FromResult((T)(object)EnglandSen);
                }

                if (typeof(T) == typeof(KS4EstablishmentPerformanceDTO))
                {
                    GetEstablishmentPerformanceCalls++;
                    return Task.FromResult((T)(object)EstablishmentPerformance);
                }

                if (typeof(T) == typeof(KS4LAPerformanceDTO))
                {
                    GetLaPerformanceCalls++;
                    return Task.FromResult((T)(object)LaPerformance);
                }

                throw new InvalidOperationException($"Unsupported type requested: {typeof(T).Name}");
            }

            public Task<EESResponseModel> GetDataSlim<T>(string id, EESRequestFilter? overrideFilter = null, CancellationToken ct = default) where T : class, new()
            {
                throw new NotImplementedException();
            }

            public Task<EESMetadataModel> GetMetadataModel(EESMappingType mappingType)
            {
                throw new NotImplementedException();
            }
        }

        private sealed class TestEstablishmentService(string laEstab) : IEstablishmentService
        {
            public int CallCount { get; private set; }

            public Task<EstablishmentMinimumServiceModel> GetEstablishmentMinimumAsync(string urn, CancellationToken ct = default)
            {
                CallCount++;
                return Task.FromResult(new EstablishmentMinimumServiceModel
                {
                    URN = urn,
                    LAESTAB = laEstab
                });
            }

            public Task<EstablishmentServiceModel> GetEstablishmentAsync(string urn, CancellationToken ct = default) =>
                throw new NotImplementedException();

            public Task<IEnumerable<EstablishmentServiceModel>> GetEstablishmentsAsync(int page, int take, CancellationToken ct = default) =>
                throw new NotImplementedException();

            public Task<IEnumerable<EstablishmentServiceModel>> GetEstablishmentsAsync(IEnumerable<string> urns, CancellationToken ct = default) =>
                throw new NotImplementedException();
        }

        private sealed class TestFileHelper : IFileHelper
        {
            public IEnumerable<BandingInformation> BandingRows { get; set; } = [];
            public IEnumerable<KS4EstablishmentInformationDTO> EstablishmentRows { get; set; } = [];

            public string GetFilePath(string fileName) => throw new NotImplementedException();

            public IEnumerable<T> ReadCSV<T>()
            {
                throw new NotImplementedException();
            }

            public IEnumerable<T> ReadCSV<T>(string fileName)
            {
                if (typeof(T) == typeof(BandingInformation))
                {
                    return (IEnumerable<T>)BandingRows;
                }

                if (typeof(T) == typeof(KS4EstablishmentInformationDTO))
                {
                    return (IEnumerable<T>)EstablishmentRows;
                }

                return [];
            }
        }

        private sealed class TestHybridCache : HybridCache
        {
            private readonly Dictionary<string, object?> _values = new(StringComparer.Ordinal);

            public override ValueTask<T> GetOrCreateAsync<TState, T>(
                string key,
                TState state,
                Func<TState, CancellationToken, ValueTask<T>> factory,
                HybridCacheEntryOptions? options = null,
                IEnumerable<string>? tags = null,
                CancellationToken cancellationToken = default)
            {
                if (_values.TryGetValue(key, out var existing) && existing is T cached)
                {
                    return ValueTask.FromResult(cached);
                }

                return CreateAndStoreAsync();

                async ValueTask<T> CreateAndStoreAsync()
                {
                    var created = await factory(state, cancellationToken);
                    _values[key] = created;
                    return created;
                }
            }

            public override ValueTask SetAsync<T>(
                string key,
                T value,
                HybridCacheEntryOptions? options = null,
                IEnumerable<string>? tags = null,
                CancellationToken cancellationToken = default)
            {
                _values[key] = value;
                return ValueTask.CompletedTask;
            }

            public override ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default)
            {
                _values.Remove(key);
                return ValueTask.CompletedTask;
            }

            public override ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default)
            {
                _values.Clear();
                return ValueTask.CompletedTask;
            }
        }
    }
}
