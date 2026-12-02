using FCSCP.Infrastructure.EES.Entities.EES;
using System;
using System.Collections.Generic;
using System.Text;

namespace FCSCP.Infrastructure.EES.Interfaces
{
    public interface IEESClientRepository
    {
        Task<EESResponseModel> GetDataQuery(Guid dataSetId, string dataSetVersion, EESRequestModel requestModel, CancellationToken cancellationToken = default);
        Task<EESMetadataModel> GetMetadata(Guid dataSetId, string dataSetVersion, CancellationToken cancellationToken = default);
    }
}
