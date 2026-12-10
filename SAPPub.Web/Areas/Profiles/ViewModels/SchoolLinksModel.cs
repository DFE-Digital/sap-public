using SAPPub.Core.Enums;
using SAPPub.Web.Helpers;
using SAPPub.Web.Models;
using SAPPub.Web.Models.SecondarySchool;

namespace SAPPub.Web.Areas.Profiles.ViewModels;

public class SchoolLinksModel
{
    public required DisplayField<DateOnly> ClosedDate { get; set; }
    public DateOnly? OpenDate { get; set; }
    public EstablishmentStatus? StatusCode { get; set; }
    public bool IsSchoolClosed => StatusCode == EstablishmentStatus.Closed;
    public int? OpenReasonId { get; set; }
    public bool HasPredecessors => Predecessors != null && Predecessors.Count > 0;
    public bool HasSuccessors => Successors != null;
    public List<SuccessorOrPredecessorDetailsModel>? Predecessors { get; set; }
    public List<SuccessorOrPredecessorDetailsModel>? Successors { get; set; }
}
