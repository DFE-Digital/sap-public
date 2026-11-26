using FCSCP.Infrastructure.EES.Configuration;

namespace FCSCP.EESGenerator.Interfaces
{
    internal interface IModelGeneratorWrapper
    {
        Task GenerateAllModels();
        Task GenerateModelFromMetadata(EESMappingType mappingType);
    }
}