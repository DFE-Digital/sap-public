using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FCSCP.Infrastructure.EES.Entities;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Repositories.EES;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace FCSCP.Infrastructure.EES.Tests.Helpers
{
    public class EESClientTests
    {
        [Fact]
        public async Task GetDataQuery_WhenSuccessful_ReturnsDeserializedResponse()
        {
            var responseJson = """
                {
                  "paging": { "page": 1, "pageSize": 1000, "totalPages": 1, "totalResults": 1 },
                  "results": [
                    {
                      "geographicLevel": "school",
                      "values": { "progress8": "0.5" }
                    }
                  ]
                }
                """;

            var handler = new SequenceHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
            });

            var client = new EESClientRepository(new HttpClient(handler), NullLogger<EESClientRepository>.Instance);

            var result = await client.GetDataQuery(Guid.NewGuid(), "2.*", new EESRequestModel { Indicators = ["progress8"] }, TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.NotNull(result.Paging);
            Assert.Equal(1, result.Paging!.TotalResults);
            Assert.NotNull(result.Results);
            Assert.Single(result.Results!);
            Assert.Equal(HttpMethod.Post, handler.LastMethod);
            Assert.Contains("/statistics/v1/data-sets/", handler.LastRequestUri);
            Assert.Contains("/query?dataSetVersion=2.*", handler.LastRequestUri);
            Assert.Contains("\"indicators\":[\"progress8\"]", handler.LastContent);
        }

        [Fact]
        public async Task GetDataQuery_WhenResponseBodyEmpty_ReturnsEmptyModel()
        {
            var handler = new SequenceHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(string.Empty, Encoding.UTF8, "application/json")
            });

            var client = new EESClientRepository(new HttpClient(handler), NullLogger<EESClientRepository>.Instance);

            var result = await client.GetDataQuery(Guid.NewGuid(), "2.*", new EESRequestModel(), TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.Null(result.Paging);
            Assert.Null(result.Results);
        }

        [Fact]
        public async Task GetDataQuery_WhenMultiplePages_ReturnsMergedResults()
        {
            var pageOneJson = """
                {
                  "paging": { "page": 1, "pageSize": 1, "totalPages": 2, "totalResults": 2 },
                  "results": [
                    {
                      "geographicLevel": "school",
                      "values": { "progress8": "0.5" }
                    }
                  ]
                }
                """;

            var pageTwoJson = """
                {
                  "paging": { "page": 2, "pageSize": 1, "totalPages": 2, "totalResults": 2 },
                  "results": [
                    {
                      "geographicLevel": "school",
                      "values": { "progress8": "0.8" }
                    }
                  ]
                }
                """;

            var handler = new SequenceHttpMessageHandler(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(pageOneJson, Encoding.UTF8, "application/json")
                },
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(pageTwoJson, Encoding.UTF8, "application/json")
                });

            var client = new EESClientRepository(new HttpClient(handler), NullLogger<EESClientRepository>.Instance);

            var result = await client.GetDataQuery(Guid.NewGuid(), "2.*", new EESRequestModel { Indicators = ["progress8"], PageSize = 1, Page = 1 }, TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.NotNull(result.Paging);
            Assert.NotNull(result.Results);
            Assert.Equal(2, result.Results!.Length);
            Assert.Equal(2, result.Paging!.TotalResults);
            Assert.Equal(2, handler.CallCount);
            Assert.Contains("\"page\":2", handler.LastContent);
        }

        [Fact]
        public async Task GetDataQuery_WhenWarningsReturned_DoesNotQueryNextPage()
        {
            var warningPageJson = """
                {
                  "paging": { "page": 1, "pageSize": 1, "totalPages": 2, "totalResults": 2 },
                  "results": [
                    {
                      "geographicLevel": "school",
                      "values": { "progress8": "0.5" }
                    }
                  ],
                  "warnings": [
                    {
                      "code": "DataSetContainsInvalidResults",
                      "message": "One or more results are invalid"
                    }
                  ]
                }
                """;

            var nextPageJson = """
                {
                  "paging": { "page": 2, "pageSize": 1, "totalPages": 2, "totalResults": 2 },
                  "results": [
                    {
                      "geographicLevel": "school",
                      "values": { "progress8": "0.8" }
                    }
                  ]
                }
                """;

            var handler = new SequenceHttpMessageHandler(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(warningPageJson, Encoding.UTF8, "application/json")
                },
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(nextPageJson, Encoding.UTF8, "application/json")
                });

            var client = new EESClientRepository(new HttpClient(handler), NullLogger<EESClientRepository>.Instance);

            var result = await client.GetDataQuery(Guid.NewGuid(), "2.*", new EESRequestModel { Indicators = ["progress8"], PageSize = 1, Page = 1 }, TestContext.Current.CancellationToken);

            Assert.NotNull(result.Warnings);
            Assert.Single(result.Warnings!);
            Assert.Equal(1, handler.CallCount);
            Assert.NotNull(result.Results);
            Assert.Single(result.Results!);
        }

        [Fact]
        public async Task GetMetadata_WhenSuccessful_ReturnsDeserializedMetadata()
        {
            var metadataJson = """
                {
                  "filters": [
                    {
                      "id": "schoolType",
                      "label": "School type",
                      "options": [ { "id": "academy", "label": "Academy" } ]
                    }
                  ],
                  "indicators": [
                    { "id": "progress8", "label": "Progress 8", "decimalPlaces": 1 }
                  ]
                }
                """;

            var handler = new SequenceHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(metadataJson, Encoding.UTF8, "application/json")
            });

            var client = new EESClientRepository(new HttpClient(handler), NullLogger<EESClientRepository>.Instance);

            var result = await client.GetMetadata(Guid.NewGuid(), "2.*", TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.Single(result.Filters!);
            Assert.Single(result.Indicators!);
            Assert.Equal(HttpMethod.Get, handler.LastMethod);
            Assert.Contains("/meta?dataSetVersion=2.*", handler.LastRequestUri);
        }

        [Fact]
        public async Task GetMetadata_WhenFirstResponseRetryable_RetriesAndReturnsResult()
        {
            var metadataJson = """
                {
                  "filters": [
                    {
                      "id": "phase",
                      "label": "Phase"
                    }
                  ]
                }
                """;

            var handler = new SequenceHttpMessageHandler(
                new HttpResponseMessage(HttpStatusCode.InternalServerError),
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(metadataJson, Encoding.UTF8, "application/json")
                });

            var client = new EESClientRepository(new HttpClient(handler), NullLogger<EESClientRepository>.Instance);

            var result = await client.GetMetadata(Guid.NewGuid(), "2.*", TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.Single(result.Filters!);
            Assert.Equal(2, handler.CallCount);
        }

        [Fact]
        public async Task GetMetadata_WhenWarningsReturned_DeserializesWarnings()
        {
            var metadataJson = """
                {
                  "filters": [
                    {
                      "id": "phase",
                      "label": "Phase"
                    }
                  ],
                  "warnings": [
                    {
                      "code": "NoDataForCriteria",
                      "message": "No metadata for supplied criteria"
                    }
                  ]
                }
                """;

            var handler = new SequenceHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(metadataJson, Encoding.UTF8, "application/json")
            });

            var client = new EESClientRepository(new HttpClient(handler), NullLogger<EESClientRepository>.Instance);

            var result = await client.GetMetadata(Guid.NewGuid(), "2.*", TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.NotNull(result.Warnings);
            Assert.Single(result.Warnings!);
            Assert.Equal(1, handler.CallCount);
        }

        private sealed class SequenceHttpMessageHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
        {
            private readonly Queue<HttpResponseMessage> _responses = new(responses);

            public int CallCount { get; private set; }
            public HttpMethod? LastMethod { get; private set; }
            public string LastRequestUri { get; private set; } = string.Empty;
            public string LastContent { get; private set; } = string.Empty;

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                CallCount++;
                LastMethod = request.Method;
                LastRequestUri = request.RequestUri?.ToString() ?? string.Empty;
                LastContent = request.Content is null
                    ? string.Empty
                    : await request.Content.ReadAsStringAsync(cancellationToken);

                if (_responses.Count == 0)
                {
                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                }

                return _responses.Dequeue();
            }
        }
    }
}
