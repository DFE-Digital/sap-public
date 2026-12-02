namespace SAPPub.Web.Areas.Profiles.ViewModels.KS2;

public class PriorAttainmentProgressSectionViewModel
{
    public required string Subject { get; init; }

    public required string LocalAuthorityName { get; init; }

    public required IReadOnlyList<PriorAttainmentProgressRowViewModel> Rows { get; init; }

}