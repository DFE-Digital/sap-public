using CsvHelper.Configuration;
using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4Performance.v2_x;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4Performance.v2_x.KS4PerformanceEstablishment;

namespace FCSCP.Infrastructure.EES.Entities.DTOs.KS4
{
    /// <summary>
    /// Not currently available via EES, file copied from BLOB to data folder
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class KS4EstablishmentInformationDTO
    {
        public static readonly string FileName = "manual_202526_information_about_schools_provisional";


        public string Id { get; set; } = string.Empty;

        public string TimePeriod { get; set; } = string.Empty;
        public string LAESTAB { get; set; } = string.Empty;
        public string? Prog8_Banding_Est_Current { get; set; }
        public string? Prog8_Banding_Est_Previous { get; set; }
        public string? Prog8_Banding_Est_Previous2 { get; set; }
        public string? PupSEN_Tot_Est_Current_Pct_Coded { get; set; }
        public string? PupEHCP_Tot_Est_Current_Pct_Coded { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class KS4EstablishmentInformationDTOMapping : ClassMap<KS4EstablishmentInformationDTO>
    {
        public KS4EstablishmentInformationDTOMapping()
        {
            Map(m => m.Id).Name("school_urn");
            Map(m => m.TimePeriod).Name("time_period");
            Map(m => m.LAESTAB).Name("school_laestab");
            Map(m => m.Prog8_Banding_Est_Current).Name("progress8_banding");
            Map(m => m.PupSEN_Tot_Est_Current_Pct_Coded).Name("sen_no_ehcp_pupil_percent");
            Map(m => m.PupEHCP_Tot_Est_Current_Pct_Coded).Name("sen_with_ehcp_pupil_percent");
        }
    }
}
