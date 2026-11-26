using FCSCP.EESGenerator.Interfaces;
using FCSCP.EESGenerator.Services;
using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading.Tasks;

namespace FCSCP.EESGenerator.Helpers
{
    [ExcludeFromCodeCoverage]
    public class ModelGeneratorWrapper(IEESAPIService eesAPI) : IModelGeneratorWrapper
    {
        private readonly IEESAPIService _eesAPI = eesAPI;

        public async Task GenerateAllModels()
        {
            await GenerateModelFromMetadata(EESMappingType.KS2PerformanceEstablishment);
            await GenerateModelFromMetadata(EESMappingType.KS2InformationEstablishment);
            await GenerateModelFromMetadata(EESMappingType.KS2PerformanceLocalAuthority);
            await GenerateModelFromMetadata(EESMappingType.KS2InformationLocalAuthority);
            await GenerateModelFromMetadata(EESMappingType.KS2PerformanceEngland);
            await GenerateModelFromMetadata(EESMappingType.KS2InformationEngland);
            await GenerateModelFromMetadata(EESMappingType.KS4PerformanceEstablishment);
        }


        public async Task GenerateModelFromMetadata(EESMappingType mappingType)
        {
            var metadataModel = await _eesAPI.GetMetadataModel(mappingType);
            if (metadataModel != null)
            {
                var mapping = EESMapping.GetMapping(mappingType);
                if (mapping != null)
                {
                    ModelGeneratorService.GenerateModelFromMetadata(metadataModel, mapping);
                    Console.WriteLine($"Metadata model {mapping.Name} generated");
                }
            }

        }
    }
}
