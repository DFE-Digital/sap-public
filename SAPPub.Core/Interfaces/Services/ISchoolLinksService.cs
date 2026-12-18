using SAPPub.Core.Entities;
using SAPPub.Core.ServiceModels;

namespace SAPPub.Core.Interfaces.Services
{
    public interface ISchoolLinksService
    {
        List<EstablishmentLinkModel>? FindPredecessorLinks(IEnumerable<EstablishmentLinks> _links);
        List<EstablishmentLinkModel>? FindSuccessorLinks(IEnumerable<EstablishmentLinks> _links);
    }
}
