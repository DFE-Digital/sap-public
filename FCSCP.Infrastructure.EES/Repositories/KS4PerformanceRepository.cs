using FCSCP.Infrastructure.EES.Entities.DTOs;
using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using FCSCP.Infrastructure.EES.Helpers;
using FCSCP.Infrastructure.EES.Interfaces;
using FCSCP.Infrastructure.EES.Mapping;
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
        IFileHelper fileHelper
        ) : IEstablishmentPerformanceRepository, ILAPerformanceRepository, IEnglandPerformanceRepository
    {
        private readonly IEESAPIService _service = service;

        private readonly IEstablishmentService _establishmentService = establishmentService;
        private readonly ILogger<KS4PerformanceRepository> _logger = logger;
        private readonly CodedLightweightParser _lightweightParser = lightweightParser;

        private readonly IFileHelper _fileHelper = fileHelper;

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
            File.WriteAllText("C:\\Working\\sap-public\\FCSCP.Infrastructure.EES\\england.json",JsonConvert.SerializeObject(mapped));
            return mapped;
        }

        public async Task<EstablishmentPerformance> GetEstablishmentPerformanceAsync(string urn, CancellationToken ct = default)
        {
            var establishmentPerformance = await _service.GetData<KS4EstablishmentPerformanceDTO>(urn, ct);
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

            //mapping non-EES data -- This should be accepted or moved away from ASAP
            var est = await _establishmentService.GetEstablishmentMinimumAsync(urn, ct);
            
            if (!establishmentInformation.Select(x => x.LAESTAB == est.LAESTAB).Any())
            {
                _logger.LogError("Found no rows in KS4EstablishmentInformationDTO file for {URN}", urn);
                throw new Exception($"Found no rows in KS4EstablishmentInformationDTO file for {urn}");
            }


            var cscpBandingsMapped = _fileHelper.ReadCSV<KS4EstablishmentInformationDTO>(KS4EstablishmentInformationDTO.FileName);

            var mapped = KS4EstablishmentPerformanceMapper.Map(_lightweightParser, establishmentPerformance, establishmentInformation, est.LAESTAB);
            File.WriteAllText("C:\\Working\\sap-public\\FCSCP.Infrastructure.EES\\establishment.json", JsonConvert.SerializeObject(mapped));
            return mapped;
        }

        public Task<IEnumerable<EstablishmentPerformance>> GetEstablishmentsPerformanceAsync(IEnumerable<string> urns, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<LAPerformance> GetLAPerformanceAsync(string laCode, CancellationToken ct = default)
        {
            var laPerformance = await _service.GetData<KS4LAPerformanceDTO>(laCode, ct);

            if (laPerformance.Id == null)
            {
                _logger.LogError("Failed to retrieve la performance or information for LA Code: {laCode}", laCode);
                throw new Exception($"Failed to retrieve la performance or information for LA Code: {laCode}");
            }

            var mapped = KS4LAPerformanceMapper.Map(_lightweightParser, laPerformance);
            File.WriteAllText("C:\\Working\\sap-public\\FCSCP.Infrastructure.EES\\localauth.json", JsonConvert.SerializeObject(mapped));
            return mapped;
        }
    }
}
