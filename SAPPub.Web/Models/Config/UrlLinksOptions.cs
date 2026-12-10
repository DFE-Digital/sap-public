namespace SAPPub.Web.Models.Config;

public class UrlLinksOptions
{
    public UrlLinkOptions PrimarySchoolAccountability { get; set; } = new();

    public UrlLinkOptions SecondarySchoolAccountabilityPriorAttainment { get; set; } = new();

    public UrlLinkOptions PrimaryAttainmentGroupingsTechnicalGuide { get; set; } = new();

    public UrlLinkOptions PrimaryAccountabilityMeasuresGuidance { get; set; } = new();
}
