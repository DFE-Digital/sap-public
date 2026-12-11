using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.DTOs;
using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Helpers;
using FCSCP.Infrastructure.EES.Interfaces;
using FCSCP.Infrastructure.EES.Mapping;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SAPPub.Core.Entities.KS4.Performance;
using SAPPub.Core.Interfaces.Repositories.KS4.Performance;
using SAPPub.Core.Interfaces.Repositories.Performance;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.Services;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace FCSCP.Infrastructure.EES.Repositories
{
    public class KS4PerformanceRepository(
        IEESAPIService service,
        ILogger<KS4PerformanceRepository> logger,
        CodedLightweightParser lightweightParser,
        IEstablishmentService establishmentService,
        IFileHelper fileHelper,
        HybridCache cache
        ) : IEstablishmentPerformanceRepository, ILAPerformanceRepository, IEnglandPerformanceRepository
    {
        private readonly IEESAPIService _service = service;
        private readonly IEstablishmentService _establishmentService = establishmentService;
        private readonly ILogger<KS4PerformanceRepository> _logger = logger;
        private readonly CodedLightweightParser _lightweightParser = lightweightParser;
        private readonly IFileHelper _fileHelper = fileHelper;
        private readonly HybridCache _cache = cache;

        public async Task<IEnumerable<EnglandPerformance>> GetAllEnglandPerformanceAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<EstablishmentPerformance>> GetAllEstablishmentPerformanceAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<LAPerformance>> GetAllLAPerformanceAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<EnglandPerformance> GetEnglandPerformanceAsync(CancellationToken ct = default)
        {
            return await _cache.GetOrCreateAsync(CacheKeys.KS4EnglandPerformance, async cancellationToken =>
            {
                var englandPerformance = await _service.GetData<KS4EnglandPerformanceDTO>("", ct);
                var englandSEN = await _service.GetData<KS4EnglandInformationSENDTO>("", ct);
                var bandingInformation = _fileHelper.ReadCSV<BandingInformation>(KS4EnglandInformationDTO.FileName);
                if (englandPerformance.Id == null)
                {
                    _logger.LogError("Failed to retrieve england performance or information");
                    throw new Exception("Failed to retrieve england performance or information");
                }
                if (!bandingInformation.Any())
                {
                    _logger.LogError("Failed to retrieve banding records from file for KS4EstablishmentInformationDTO");
                    throw new Exception("Failed to retrieve banding records from file for KS4EstablishmentInformationDTO");
                }
                var mapped = KS4PerformanceMapper.Map(_lightweightParser, bandingInformation, englandPerformance, englandSEN);
                return mapped;
            }, cancellationToken: ct);
        }

        public async Task<EstablishmentPerformance> GetEstablishmentPerformanceAsync(string urn, CancellationToken ct = default)
        {
            return await _cache.GetOrCreateAsync($"{CacheKeys.KS4EstablishmentPerformance}:{urn}", async cancellationToken =>
            {

                var est = await _establishmentService.GetEstablishmentMinimumAsync(urn, ct);

                var establishmentPerformance = await _service.GetData<KS4EstablishmentPerformanceDTO>(est.LAESTAB, ct);
                var establishmentInformation = _fileHelper.ReadCSV<KS4EstablishmentInformationDTO>(KS4EstablishmentInformationDTO.FileName);

                if (establishmentPerformance.Id == null)
                {
                    _logger.LogError("Failed to retrieve establishment performance or information for URN: {URN}", urn);
                    throw new Exception($"Failed to retrieve establishment performance or information for URN: {urn}");
                }
                if (!establishmentInformation.Any())
                {
                    _logger.LogError("Failed to retrieve establishment records from file for KS4EstablishmentInformationDTO");
                    throw new Exception("Failed to retrieve establishment records from file for KS4EstablishmentInformationDTO");
                }
                if (!establishmentInformation.Select(x => x.LAESTAB == est.LAESTAB).Any())
                {
                    _logger.LogError("Found no rows in KS4EstablishmentInformationDTO file for {URN}", urn);
                    throw new Exception($"Found no rows in KS4EstablishmentInformationDTO file for {urn}");
                }

                //mapping non-EES data -- This should be accepted or moved away from ASAP
                var cscpBandingsMapped = _fileHelper.ReadCSV<KS4EstablishmentInformationDTO>(KS4EstablishmentInformationDTO.FileName);

                var mapped = KS4EstablishmentPerformanceMapper.Map(_lightweightParser, urn, establishmentPerformance, establishmentInformation, est.LAESTAB);
                return mapped;
            }, cancellationToken: ct);
        }

        public Task<IEnumerable<EstablishmentPerformance>> GetEstablishmentsPerformanceAsync(IEnumerable<string> urns, CancellationToken ct = default)
        {
            if (urns is null)
            {
                return Task.FromResult(Enumerable.Empty<EstablishmentPerformance>());
            }

            var validUrns = urns
                .Where(urn => !string.IsNullOrWhiteSpace(urn))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (validUrns.Count == 0)
            {
                return Task.FromResult(Enumerable.Empty<EstablishmentPerformance>());
            }

            return GetEstablishmentsPerformanceAsyncInternal(validUrns, ct);
        }

        private async Task<IEnumerable<EstablishmentPerformance>> GetEstablishmentsPerformanceAsyncInternal(
            IReadOnlyCollection<string> urns,
            CancellationToken ct)
        {
            var tasks = urns.Select(urn => GetEstablishmentPerformanceAsync(urn, ct));
            var results = await Task.WhenAll(tasks);
            return results;
        }

        public async Task<LAPerformance> GetLAPerformanceAsync(string laCode, CancellationToken ct = default)
        {
            return await _cache.GetOrCreateAsync($"{CacheKeys.KS4LAPerformance}:{laCode}", async cancellationToken =>
            {
                var laPerformance = await _service.GetData<KS4LAPerformanceDTO>(laCode, ct);

                if (laPerformance.Id == null)
                {
                    _logger.LogError("Failed to retrieve la performance or information for LA Code: {laCode}", laCode);
                    throw new Exception($"Failed to retrieve la performance or information for LA Code: {laCode}");
                }

                var mapped = KS4LAPerformanceMapper.Map(_lightweightParser, laPerformance);
                return mapped;
            }, cancellationToken: ct);
        }
    }
}
