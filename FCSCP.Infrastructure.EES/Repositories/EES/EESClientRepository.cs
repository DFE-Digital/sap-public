using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace FCSCP.Infrastructure.EES.Repositories.EES
{

    public class EESClientRepository : IEESClientRepository
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<EESClientRepository> _logger;

        private static readonly TimeSpan[] RetryDelays =
        [
            TimeSpan.FromMilliseconds(250),
            TimeSpan.FromMilliseconds(500),
            TimeSpan.FromSeconds(1)
        ];

        private static readonly HttpStatusCode[] retryStatuses =
        [
            HttpStatusCode.GatewayTimeout,
            HttpStatusCode.RequestTimeout,
            HttpStatusCode.InternalServerError
        ];

        public EESClientRepository(HttpClient httpClient, ILogger<EESClientRepository> logger)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(EESConstants.BaseAPIUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(10);
            _logger = logger;
        }

        public async Task<EESResponseModel> GetDataQuery(
            Guid dataSetId,
            string dataSetVersion,
            EESRequestModel requestModel,
            CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("EES: Queried data with {0} and version {1}", dataSetId, dataSetVersion);

            var startingPage = requestModel.Page > 0 ? requestModel.Page : 1;
            var currentPage = startingPage;
            var totalPages = startingPage;
            var allResults = new List<EESResponseResult>();
            var allWarnings = new List<EESWarnings>();
            EESResponsePaging? lastPaging = null;

            do
            {
                var pagedRequest = new EESRequestModel
                {
                    Indicators = requestModel.Indicators,
                    IsDebug = requestModel.IsDebug,
                    PageSize = requestModel.PageSize,
                    Page = currentPage,
                    Criteria = requestModel.Criteria
                };

                using var response = await ExecuteWithRetryAsync(async () =>
                {
                    using var requestMessage = new HttpRequestMessage(
                        HttpMethod.Post, $"/statistics/v1/data-sets/{dataSetId}/query?dataSetVersion={dataSetVersion}");

                    requestMessage.Content = new StringContent(
                        JsonConvert.SerializeObject(pagedRequest, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore }),
                        Encoding.UTF8, "application/json"
                        );

                    requestMessage.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                    return await _httpClient.SendAsync(requestMessage, cancellationToken);
                }, cancellationToken);

                if (response == null || !response.IsSuccessStatusCode)
                {
                    _logger.LogError("EES: Query response null with {dataSetId} and version {dataSetVersion}", dataSetId, dataSetVersion);
                    return new EESResponseModel();
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(responseContent))
                {
                    _logger.LogError("EES: Query content null with {dataSetId} and version {dataSetVersion}", dataSetId, dataSetVersion);
                    return new EESResponseModel();
                }

                var pageResult = JsonConvert.DeserializeObject<EESResponseModel>(responseContent);
                if (pageResult == null)
                {
                    _logger.LogError("EES: Query deserialization failed with {dataSetId} and version {dataSetVersion}", dataSetId, dataSetVersion);
                    return new EESResponseModel();
                }

                if (pageResult.Results != null && pageResult.Results.Length > 0)
                {
                    allResults.AddRange(pageResult.Results);
                }

                if (pageResult.Warnings != null && pageResult.Warnings.Length > 0)
                {
                    allWarnings.AddRange(pageResult.Warnings);
                    LogWarnings("query", dataSetId, dataSetVersion, pageResult.Warnings);

                    return new EESResponseModel
                    {
                        Paging = pageResult.Paging,
                        Results = allResults.Count == 0 ? null : [.. allResults],
                        Warnings = [.. allWarnings]
                    };
                }

                if (pageResult.Paging == null)
                {
                    return new EESResponseModel
                    {
                        Paging = null,
                        Results = allResults.Count == 0 ? null : [.. allResults],
                        Warnings = allWarnings.Count == 0 ? null : [.. allWarnings]
                    };
                }

                lastPaging = pageResult.Paging;
                totalPages = Math.Max(pageResult.Paging.TotalPages, currentPage);
                currentPage++;
            }
            while (currentPage <= totalPages);

            if (lastPaging != null)
            {
                lastPaging.Page = startingPage;
                lastPaging.PageSize = requestModel.PageSize;
                lastPaging.TotalPages = 1;
                lastPaging.TotalResults = allResults.Count;
            }


            return new EESResponseModel
            {
                Paging = lastPaging,
                Results = allResults.Count == 0 ? null : [.. allResults],
                Warnings = allWarnings.Count == 0 ? null : [.. allWarnings]
            };
        }

        public async Task<EESMetadataModel> GetMetadata(
            Guid dataSetId,
            string dataSetVersion,
            CancellationToken cancellationToken = default)
        {

            _logger.LogInformation("EES: Queried metadata with {0} and version {1}", dataSetId, dataSetVersion);

            using var response = await ExecuteWithRetryAsync(async () =>
            {
                using var requestMessage = new HttpRequestMessage(
                    HttpMethod.Get, $"/statistics/v1/data-sets/{dataSetId}/meta?dataSetVersion={dataSetVersion}");
                return await _httpClient.SendAsync(requestMessage, cancellationToken);
            }, cancellationToken);

            if (response != null && response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(responseContent))
                {
                    _logger.LogError("EES: Query content null with {dataSetId} and version {dataSetVersion}", dataSetId, dataSetVersion);

                    return new EESMetadataModel();
                }
                var result = JsonConvert.DeserializeObject<EESMetadataModel>(responseContent);
                if (result?.Warnings != null && result.Warnings.Length > 0)
                {
                    LogWarnings("metadata", dataSetId, dataSetVersion, result.Warnings);
                }

                return result ?? new EESMetadataModel();
            }

            _logger.LogError("EES: Metadata response null with {dataSetId} and version {dataSetVersion}", dataSetId, dataSetVersion);
            return new EESMetadataModel();
        }

        private void LogWarnings(string endpoint, Guid dataSetId, string dataSetVersion, IEnumerable<EESWarnings> warnings)
        {
            foreach (var warning in warnings)
            {
                _logger.LogWarning(
                    "EES: {Endpoint} warning for {dataSetId} version {dataSetVersion}. Code: {Code}. Message: {Message}",
                    endpoint,
                    dataSetId,
                    dataSetVersion,
                    warning.Code,
                    warning.Message);
            }
        }



        private static bool ShouldRetry(HttpResponseMessage? response)
        {
            if (response == null)
            {
                return true;
            }

            if (retryStatuses.Contains(response.StatusCode))
            {
                return true;
            }

            var statusCode = (int)response.StatusCode;
            return statusCode == 429 || statusCode >= 500;
        }

        private static async Task<HttpResponseMessage?> ExecuteWithRetryAsync(
                Func<Task<HttpResponseMessage>> operation,
                CancellationToken cancellationToken)
        {
            for (var attempt = 0; attempt <= RetryDelays.Length; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    var response = await operation();
                    if (!ShouldRetry(response) || attempt == RetryDelays.Length)
                    {
                        return response;
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch
                {
                    if (attempt == RetryDelays.Length)
                    {
                        return null;
                    }
                }

                await Task.Delay(RetryDelays[attempt], cancellationToken);
            }

            return null;
        }
    }
}
