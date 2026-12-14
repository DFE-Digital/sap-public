using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Helpers;
using FCSCP.Infrastructure.EES.Interfaces;
using FCSCP.Infrastructure.EES.Repositories;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging.Abstractions;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.ServiceModels;
using SAPPub.Infrastructure.Mapping.ValueCodes;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4SubjectEntries.v2_x.KS4SubjectEntriesRecords;

namespace FCSCP.Infrastructure.EES.Tests.Repositories
{
    public class KS4EstablishmentSubjectEntriesRepositoryTests
    {
        [Fact]
        public async Task GetGcseSubjectEntriesByUrnAsync_MapsSortsAndUsesGcseFilter()
        {
            var ees = new TestEesApiService
            {
                DataToReturn = CreateResponse(
                    CreateResult("  custom-subject  ", "12", Filters.Qualification.GCSE91FullCourse),
                    CreateResult(Filters.Subject.EnglishLanguage, "20", Filters.Qualification.GCSE91FullCourseDoubleAward))
            };
            var establishments = new TestEstablishmentService("2011001");
            var sut = CreateSut(ees, establishments);

            var result = (await sut.GetGcseSubjectEntriesByUrnAsync("100001", TestContext.Current.CancellationToken)).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(["custom-subject", "English Language"], result.Select(x => x.Subject).ToArray());

            var english = result.Single(x => x.Subject == "English Language");
            Assert.Equal("GCSE", english.Qualification);
            Assert.Equal("20", english.TotalNumberOfEntries);

            var custom = result.Single(x => x.Subject == "custom-subject");
            Assert.Equal("GCSE", custom.Qualification);
            Assert.Equal("12", custom.TotalNumberOfEntries);

            Assert.Equal("2011001", ees.LastId);
            Assert.NotNull(ees.LastFilter?.In);
            Assert.Contains(Filters.Qualification.GCSE91FullCourse, ees.LastFilter!.In!);
            Assert.Contains(Filters.Qualification.GCSE91FullCourseDoubleAward, ees.LastFilter.In!);
            Assert.NotNull(ees.LastFilter.NotIn);
            Assert.Contains(Filters.Qualification.VRQLevel2, ees.LastFilter.NotIn!);
            Assert.Contains(Filters.Qualification.FreeStandingMathsQualLevel3, ees.LastFilter.NotIn!);
        }

        [Fact]
        public async Task GetVocationalAwardSubjectEntriesByUrnAsync_UsesVocationalFilterAndMapsQualification()
        {
            var ees = new TestEesApiService
            {
                DataToReturn = CreateResponse(
                    CreateResult(Filters.Subject.EnglishLiterature, "7", Filters.Qualification.VRQLevel2))
            };
            var sut = CreateSut(ees, new TestEstablishmentService("2011001"));

            var result = (await sut.GetVocationalAwardSubjectEntriesByUrnAsync("100001", TestContext.Current.CancellationToken)).ToList();

            var row = Assert.Single(result);
            Assert.Equal("English Literature", row.Subject);
            Assert.Equal("Vocational", row.Qualification);
            Assert.Equal("7", row.TotalNumberOfEntries);
            Assert.NotNull(ees.LastFilter?.In);
            Assert.Contains(Filters.Qualification.VRQLevel2, ees.LastFilter!.In!);
        }

        [Fact]
        public async Task GetOtherSubjectEntriesByUrnAsync_UsesNotInFilterAndDictionaryQualificationLookup()
        {
            var ees = new TestEesApiService
            {
                DataToReturn = CreateResponse(
                    CreateResult(Filters.Subject.EnglishLanguage, "5", Filters.Qualification.FreeStandingMathsQualLevel3))
            };
            var sut = CreateSut(ees, new TestEstablishmentService("2011001"));

            var result = (await sut.GetOtherSubjectEntriesByUrnAsync("100001", TestContext.Current.CancellationToken)).ToList();

            var row = Assert.Single(result);
            Assert.Equal("English Language", row.Subject);
            Assert.Equal("FSMQ", row.Qualification);
            Assert.Equal("5", row.TotalNumberOfEntries);

            Assert.NotNull(ees.LastFilter?.NotIn);
            Assert.Contains(Filters.Qualification.GCSE91FullCourse, ees.LastFilter!.NotIn!);
            Assert.Contains(Filters.Qualification.VRQLevel2, ees.LastFilter.NotIn!);
            Assert.Null(ees.LastFilter.In);
        }

        [Fact]
        public async Task GetGcseSubjectEntriesByUrnAsync_WhenCalledTwice_UsesCache()
        {
            var ees = new TestEesApiService
            {
                DataToReturn = CreateResponse(CreateResult(Filters.Subject.EnglishLanguage, "10", Filters.Qualification.GCSE91FullCourse))
            };
            var establishments = new TestEstablishmentService("2011001");
            var sut = CreateSut(ees, establishments);

            _ = await sut.GetGcseSubjectEntriesByUrnAsync("100001", TestContext.Current.CancellationToken);
            _ = await sut.GetGcseSubjectEntriesByUrnAsync("100001", TestContext.Current.CancellationToken);

            Assert.Equal(1, establishments.CallCount);
            Assert.Equal(1, ees.GetDataSlimCallCount);
        }

        private static KS4EstablishmentSubjectEntriesRepository CreateSut(TestEesApiService ees, TestEstablishmentService establishments)
        {
            var parser = new CodedLightweightParser(new ReasonCodeLookup([]));

            return new KS4EstablishmentSubjectEntriesRepository(
                ees,
                NullLogger<KS4EstablishmentSubjectEntriesRepository>.Instance,
                parser,
                establishments,
                new TestFileHelper(),
                new TestHybridCache());
        }

        private static EESResponseResult CreateResult(string subjectFilterValue, string entries, string qualificationFilterValue)
        {
            return new EESResponseResult
            {
                Filters = new Dictionary<string, string>
                {
                    [Filters.Grade.__ParentId] = Filters.Grade.TotalExamEntries,
                    [Filters.Subject.__ParentId] = subjectFilterValue,
                    [Filters.Qualification.__ParentId] = qualificationFilterValue
                },
                Values = new Dictionary<string, string>
                {
                    [Identifiers.NumberOfEntriesAtGrade] = entries
                }
            };
        }

        private static EESResponseModel CreateResponse(params EESResponseResult[] results)
        {
            return new EESResponseModel { Results = results };
        }

        private sealed class TestEesApiService : IEESAPIService
        {
            public EESResponseModel DataToReturn { get; set; } = new() { Results = [] };
            public int GetDataSlimCallCount { get; private set; }
            public string LastId { get; private set; } = string.Empty;
            public EESRequestFilter? LastFilter { get; private set; }

            public Task<T> GetData<T>(string id, CancellationToken ct = default) where T : class, new()
            {
                throw new NotImplementedException();
            }

            public Task<EESResponseModel> GetDataSlim<T>(string id, EESRequestFilter? overrideFilter = null, CancellationToken ct = default) where T : class, new()
            {
                GetDataSlimCallCount++;
                LastId = id;
                LastFilter = overrideFilter;
                return Task.FromResult(DataToReturn);
            }

            public Task<EESMetadataModel> GetMetadataModel(FCSCP.Infrastructure.EES.Configuration.EESMappingType mappingType)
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
            public string GetFilePath(string fileName) => throw new NotImplementedException();
            public IEnumerable<T> ReadCSV<T>() => throw new NotImplementedException();
            public IEnumerable<T> ReadCSV<T>(string fileName) => throw new NotImplementedException();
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
