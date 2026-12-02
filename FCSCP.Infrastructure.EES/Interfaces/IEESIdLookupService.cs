using FCSCP.Infrastructure.EES.Entities.EES;

namespace FCSCP.Infrastructure.EES.Interfaces
{
    public interface IEESIdLookupService
    {
        bool TryGetById(string id, out EESIdLookupItem? match);
        bool TryGetByCode(string code, out EESIdLookupItem? match);
        bool TryGetByIdOrCode(string idOrCode, out EESIdLookupItem? match);
        string? GetConstituentPart(string idOrCode);
    }
}
