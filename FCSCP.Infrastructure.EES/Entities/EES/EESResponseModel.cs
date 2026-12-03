using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace FCSCP.Infrastructure.EES.Entities.EES
{
    [ExcludeFromCodeCoverage]
    public class EESResponseModel
    {
        [JsonProperty("paging")]
        public EESResponsePaging? Paging { get; set; }

        [JsonProperty("results")]
        public EESResponseResult[]? Results { get; set; }
        [JsonProperty("warnings")]
        public EESWarnings[]? Warnings { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class EESResponsePaging
    {
        [JsonProperty("page")]
        public int Page { get; set; }
        [JsonProperty("pageSize")]
        public int PageSize { get; set; }
        [JsonProperty("totalPages")]
        public int TotalPages { get; set; }
        [JsonProperty("totalResults")]
        public int TotalResults { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class EESResponseResult
    {
        [JsonProperty("timePeriod")]
        public EESRequestTimePeriod? TimePeriod { get; set; }

        [JsonProperty("geographicLevel")]
        public string? GeographicLevel { get; set; }

        [JsonProperty("locations")]
        public Dictionary<string, string>? Locations { get; set; }

        [JsonProperty("filters")]
        public Dictionary<string, string>? Filters { get; set; }

        [JsonProperty("values")]
        public Dictionary<string, string>? Values { get; set; }

    }

    [ExcludeFromCodeCoverage]
    public class EESWarnings
    {
        [JsonProperty("message")]
        public string? Message{ get; set; }

        [JsonProperty("code")]
        public string? Code { get; set; }
    }
}
