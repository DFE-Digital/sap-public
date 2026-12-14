using CsvHelper.Configuration;
using FCSCP.Infrastructure.EES.Entities.DTOs.KS4;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace FCSCP.Infrastructure.EES.Entities.DTOs
{
    [ExcludeFromCodeCoverage]
    public class BandingInformation
    {
        public string TimePeriod { get; set; } = string.Empty;
        public string ProgressBanding { get; set; } = string.Empty;
        public string Percentage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    [ExcludeFromCodeCoverage]
    public class BandingInformationMapping : ClassMap<BandingInformation>
    {
        public BandingInformationMapping()
        {
            Map(m => m.TimePeriod).Name("time_period");
            Map(m => m.ProgressBanding).Name("progress_banding");
            Map(m => m.Percentage).Name("percent_schools");
            Map(m => m.Description).Name("banding_description");
        }
    }

}
