using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
using System;
using System.Collections.Generic;
using System.Text;

namespace FCSCP.Infrastructure.EES.Interfaces
{
    public interface IEESAPIService
    {
        Task<T> GetData<T>(string id, CancellationToken ct = default) where T : class, new();
        Task<IEnumerable<T>> GetData<T>(string[] ids, CancellationToken ct = default) where T : class, new();
        Task<EESResponseModel> GetDataSlim<T>(string[] ids, EESRequestFilter? overrideFilter = null, CancellationToken ct = default) where T : class, new();
        Task<EESMetadataModel> GetMetadataModel(EESMappingType mappingType);
    }
}
