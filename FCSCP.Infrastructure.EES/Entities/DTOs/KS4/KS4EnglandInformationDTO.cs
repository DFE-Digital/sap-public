using FCSCP.Infrastructure.EES.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4Performance.v2_x.KS4PerformanceLocalAuthorityNational;

namespace FCSCP.Infrastructure.EES.Entities.DTOs.KS4
{
    [ExcludeFromCodeCoverage]
    public class KS4EnglandInformationDTO
    {
        public static readonly string FileName = "manual_Banding_information_KS4";

        public string Id { get; set; } = string.Empty;

        public string? Prog8Band_Band1_Eng_Previous_Pct_Coded { get; set; }
        public string? Prog8Band_Band1_Eng_Previous_Desc { get; set; }
        public string? Prog8Band_Band2_Eng_Previous_Pct_Coded { get; set; }
        public string? Prog8Band_Band2_Eng_Previous_Desc { get; set; }
        public string? Prog8Band_Band3_Eng_Previous_Pct_Coded { get; set; }
        public string? Prog8Band_Band3_Eng_Previous_Desc { get; set; }
        public string? Prog8Band_Band4_Eng_Previous_Pct_Coded { get; set; }
        public string? Prog8Band_Band4_Eng_Previous_Desc { get; set; }
        public string? Prog8Band_Band5_Eng_Previous_Pct_Coded { get; set; }
        public string? Prog8Band_Band5_Eng_Previous_Desc { get; set; }

        public string? Prog8Band_Band1_Eng_Previous2_Pct_Coded { get; set; }
        public string? Prog8Band_Band1_Eng_Previous2_Desc { get; set; }
        public string? Prog8Band_Band2_Eng_Previous2_Pct_Coded { get; set; }
        public string? Prog8Band_Band2_Eng_Previous2_Desc { get; set; }
        public string? Prog8Band_Band3_Eng_Previous2_Pct_Coded { get; set; }
        public string? Prog8Band_Band3_Eng_Previous2_Desc { get; set; }
        public string? Prog8Band_Band4_Eng_Previous2_Pct_Coded { get; set; }
        public string? Prog8Band_Band4_Eng_Previous2_Desc { get; set; }
        public string? Prog8Band_Band5_Eng_Previous2_Pct_Coded { get; set; }
        public string? Prog8Band_Band5_Eng_Previous2_Desc { get; set; }
    }
}