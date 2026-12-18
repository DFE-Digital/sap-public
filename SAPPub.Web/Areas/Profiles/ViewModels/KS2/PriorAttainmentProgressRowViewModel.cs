using SAPPub.Core.ValueObjects;
using SAPPub.Web.Helpers;

namespace SAPPub.Web.Areas.Profiles.ViewModels.KS2;

public class PriorAttainmentProgressRowViewModel
{
    public required string Id { get; init; }

    public required string StartingPoint { get; init; }

    public required DisplayField<CodedDouble> Score { get; init; }

    public required DisplayField<CodedDouble> LocalAuthorityScore { get; init; }

    public required DisplayField<CodedDouble> EnglandScore { get; init; }
}
