using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace FCSCP.Infrastructure.EES.Configuration
{
    [ExcludeFromCodeCoverage]
    public static class CacheKeys
    {
        public static readonly string KS4EnglandPerformance = "KS4Eng";
        public static readonly string KS4LAPerformance = "KS4LA";
        public static readonly string KS4EstablishmentPerformance = "KS4Est";

        public static readonly string KS4SubjectEntries = "KS4Sub";
    }
}
