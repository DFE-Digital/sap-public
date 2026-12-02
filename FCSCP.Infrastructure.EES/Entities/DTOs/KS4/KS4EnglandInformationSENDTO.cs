using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.EnglandInformation.v1_x.EnglandSENInformation;

namespace FCSCP.Infrastructure.EES.Entities.DTOs.KS4
{
    /// <summary>
    /// Named KS4 currently, might expand to KS2 and possibly KS5 as time progresses. If so, rename.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class KS4EnglandInformationSENDTO
    {
        private const string CurrentTimePeriod = EESYearConstants.Year202526;

        public string Id { get; set; } = string.Empty;


        [EESInput(
            Identifiers.PercentageOfPupils,
            CurrentTimePeriod,
            Filters.HospitalSchoolFlag.No,
            Filters.PhaseTypeOfSchool.StateFundedSecondary,
            Filters.PupilSENProvision.SENSupportSENWithoutAnEHCPlan,
            Filters.SchoolTypeDetailed.Total)]
        public string? PupSEN_Tot_Eng_Current_Pct_Coded { get; set; }

        [EESInput(
            Identifiers.PercentageOfPupils,
            CurrentTimePeriod,
            Filters.HospitalSchoolFlag.No,
            Filters.PhaseTypeOfSchool.StateFundedSecondary,
            Filters.PupilSENProvision.EducationHealthAndCarePlan,
            Filters.SchoolTypeDetailed.Total)]
        public string? PupEHCP_Tot_Eng_Current_Pct_Coded { get; set; }
    }
}