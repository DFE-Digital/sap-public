using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.DTOs;
using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Helpers;
using FCSCP.Infrastructure.EES.Interfaces;
using FCSCP.Infrastructure.EES.Mapping;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using SAPPub.Core.Interfaces.Repositories.SubjectEntries;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.ServiceModels.Performance;
using SAPPub.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4SubjectEntries.v2_x.KS4SubjectEntriesRecords;

namespace FCSCP.Infrastructure.EES.Repositories
{
    public class KS4EstablishmentSubjectEntriesRepository
        (IEESAPIService service,
        ILogger<KS4EstablishmentSubjectEntriesRepository> logger,
        CodedLightweightParser lightweightParser,
        IEstablishmentService establishmentService,
        IFileHelper fileHelper,
        HybridCache cache
        )
        : IKS4EstablishmentSubjectEntriesRepository
    {
        private readonly IEESAPIService _service = service;
        private readonly IEstablishmentService _establishmentService = establishmentService;
        private readonly ILogger<KS4EstablishmentSubjectEntriesRepository> _logger = logger;
        private readonly CodedLightweightParser _lightweightParser = lightweightParser;
        private readonly IFileHelper _fileHelper = fileHelper;
        private readonly HybridCache _cache = cache;


        public async Task<IEnumerable<SubjectsEnteredModel>> GetGcseSubjectEntriesByUrnAsync(string urn, CancellationToken ct = default)
        {
            return await _cache.GetOrCreateAsync<IEnumerable<SubjectsEnteredModel>>($"{CacheKeys.KS4SubjectEntries}:GCSE:{urn}", async cancellationToken =>
            {
                var est = await _establishmentService.GetEstablishmentMinimumAsync(urn, ct);

                var negativeList = new List<string>();
                negativeList.AddRange([.. KS4EstablishmentSubjectEntryDTO.OtherSubjectLookup.Select(x => x.Key)]);
                negativeList.AddRange(KS4EstablishmentSubjectEntryDTO.VocationalSubjects);

                var gcseSubjects = await _service.GetDataSlim<KS4EstablishmentSubjectEntryRowDTO>(est.LAESTAB,
                    new EESRequestFilter
                    {
                        In = KS4EstablishmentSubjectEntryDTO.GCSESubjects,
                        NotIn = negativeList,
                    }, ct
                    );

                var mappedData = KS4EstablishmentSubjectEntryDTO.MapGCSE(gcseSubjects);

                return mappedData != null ? mappedData
                    .Select(r => new SubjectsEnteredModel
                    {
                        Subject = r.Subject?.Trim(),
                        Qualification = r.QualificationType,
                        TotalNumberOfEntries = r.NumberAchieving
                    })
                    .OrderBy(r => r.Subject)
                    .ToList() : [];
            }, cancellationToken: ct);
        }

        public async Task<IEnumerable<SubjectsEnteredModel>> GetOtherSubjectEntriesByUrnAsync(string urn, CancellationToken ct = default)
        {
            return await _cache.GetOrCreateAsync<IEnumerable<SubjectsEnteredModel>>($"{CacheKeys.KS4SubjectEntries}:Other:{urn}", async cancellationToken =>
            {
                var est = await _establishmentService.GetEstablishmentMinimumAsync(urn, ct);

                var negativeList = new List<string>();
                negativeList.AddRange(KS4EstablishmentSubjectEntryDTO.GCSESubjects);
                negativeList.AddRange(KS4EstablishmentSubjectEntryDTO.VocationalSubjects);

                var gcseSubjects = await _service.GetDataSlim<KS4EstablishmentSubjectEntryRowDTO>(est.LAESTAB,
                    new EESRequestFilter
                    {
                        NotIn = negativeList
                    }, ct
                    );

                var mappedData = KS4EstablishmentSubjectEntryDTO.MapOther(gcseSubjects);

                return mappedData != null ? mappedData
                    .Select(r => new SubjectsEnteredModel
                    {
                        Subject = r.Subject?.Trim(),
                        Qualification = r.QualificationType,
                        TotalNumberOfEntries = r.NumberAchieving
                    })
                    .OrderBy(r => r.Subject) : new List<SubjectsEnteredModel>();
            }, cancellationToken: ct);
        }


        public async Task<IEnumerable<SubjectsEnteredModel>> GetVocationalAwardSubjectEntriesByUrnAsync(string urn, CancellationToken ct = default)
        {
            return await _cache.GetOrCreateAsync<IEnumerable<SubjectsEnteredModel>>($"{CacheKeys.KS4SubjectEntries}:Vocational:{urn}", async cancellationToken =>
            {
                var est = await _establishmentService.GetEstablishmentMinimumAsync(urn, ct);

                var negativeList = new List<string>();
                negativeList.AddRange([.. KS4EstablishmentSubjectEntryDTO.OtherSubjectLookup.Select(x => x.Key)]);
                negativeList.AddRange(KS4EstablishmentSubjectEntryDTO.GCSESubjects);

                var gcseSubjects = await _service.GetDataSlim<KS4EstablishmentSubjectEntryRowDTO>(est.LAESTAB,
                    new EESRequestFilter
                    {
                        In = KS4EstablishmentSubjectEntryDTO.VocationalSubjects,
                        NotIn = negativeList
                    }, ct
                    );

                var mappedData = KS4EstablishmentSubjectEntryDTO.MapVocational(gcseSubjects);

                return mappedData != null ? mappedData
                    .Select(r => new SubjectsEnteredModel
                    {
                        Subject = r.Subject?.Trim(),
                        Qualification = r.QualificationType,
                        TotalNumberOfEntries = r.NumberAchieving
                    })
                    .OrderBy(r => r.Subject) : new List<SubjectsEnteredModel>();
            }, cancellationToken: ct);
        }
    }
}
