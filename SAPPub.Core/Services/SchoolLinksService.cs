using SAPPub.Core.Entities;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.ServiceModels;

namespace SAPPub.Core.Services
{
    public class SchoolLinksService() : ISchoolLinksService
    {
        public List<EstablishmentLinkModel>? FindSuccessorLinks(IEnumerable<EstablishmentLinks> _links)
        {
            var sucessorLinks = (_links != null && _links.Any())
                ? _links?
                    .Where(l => l.Urn is not null && l.LinkType is not null && l.LinkType.Contains("Successor"))
                    .Select(l => new EstablishmentLinkModel
                    {
                        Urn = l.LinkUrn!,
                        Name = l.LinkName!,
                    })
                    .ToList()
                : null;
            return sucessorLinks;
        }

        public List<EstablishmentLinkModel>? FindPredecessorLinks(IEnumerable<EstablishmentLinks> _links)
        {
            var predecessorLinks = (_links != null && _links.Any())
                ? _links?
                    .Where(l => l.Urn is not null && l.LinkType is not null && l.LinkType.Contains("Predecessor"))
                    .Select(l => new EstablishmentLinkModel
                    {
                        Urn = l.LinkUrn!,
                        Name = l.LinkName!,
                    })
                    .ToList()
                : null;
            return predecessorLinks;
        }
    }
}
