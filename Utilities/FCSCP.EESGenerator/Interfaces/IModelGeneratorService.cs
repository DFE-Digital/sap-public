using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;

namespace FCSCP.EESGenerator.Interfaces
{
    public interface IModelGeneratorService
    {
        static abstract void GenerateModelFromMetadata(EESMetadataModel metadata, EESMapping mapping);
    }
}