using FCSCP.Infrastructure.EES.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4Performance.v2_x.KS4PerformanceLocalAuthorityNational;

namespace FCSCP.Infrastructure.EES.Entities.DTOs.KS4
{
    [ExcludeFromCodeCoverage]
    public class KS4EnglandInformationSENDTO
    {
        public string Id { get; set; } = string.Empty;

        public string? PupSEN_Tot_Eng_Current_Pct_Coded { get; set; }
        public string? PupEHCP_Tot_Eng_Current_Pct_Coded { get; set; }
    }
}