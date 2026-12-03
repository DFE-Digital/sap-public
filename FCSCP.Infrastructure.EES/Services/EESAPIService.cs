using FCSCP.Infrastructure.EES.Configuration;
using FCSCP.Infrastructure.EES.Entities;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Helpers;
using FCSCP.Infrastructure.EES.Interfaces;
using GeoAPI.Geometries;
using Newtonsoft.Json;
using SAPPub.Core.Entities.KS4.Performance;
using SAPPub.Infrastructure.EES.Service;

namespace FCSCP.Infrastructure.EES.Services
{


    public class EESAPIService(
        IEESClientRepository client,
        Func<Type, EESMappingType>? mappingTypeResolver = null,
        Func<EESMappingType, EESMapping?>? mappingResolver = null,
        Func<string, IEESIdLookupService>? lookupServiceFactory = null) : IEESAPIService
    {
        private readonly IEESClientRepository _client = client;
        private readonly Func<Type, EESMappingType> _mappingTypeResolver = mappingTypeResolver ?? EESMapping.LookupFromModel;
        private readonly Func<EESMappingType, EESMapping?> _mappingResolver = mappingResolver ?? EESMapping.GetMapping;
        private readonly Func<string, IEESIdLookupService> _lookupServiceFactory = lookupServiceFactory ?? (lookupFilePath => new EESIdLookupService(lookupFilePath));

        public async Task<T> GetData<T>(string id, CancellationToken ct = default) where T : class, new()
        {
            var result = await GetData<T>(id.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), ct);
            return result.FirstOrDefault() ?? new T();
        }


        public async Task<IEnumerable<T>> GetData<T>(string[] ids, CancellationToken ct = default) where T : class, new()
        {
            var configurationType = _mappingTypeResolver(typeof(T));

            var configurationMapping = _mappingResolver(configurationType) ?? throw new ArgumentException($"No mapping found for {configurationType}", nameof(configurationType));

            var lookupFilePath = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                $"LookupList_{configurationMapping.FilterIdType}.json");

            var lookupService = _lookupServiceFactory(lookupFilePath);
            var inputMapped = EESTransformations.GetInputMap<T>();

            var distinctFilters = inputMapped.SelectMany(x => x.Filters).Distinct();
            var distinctTimePeriods = inputMapped.Select(x => x.TimePeriod).Distinct().Select(x => new EESRequestTimePeriod { Period = x, Code = EESConstants.YearIdentifier });

            var filterProperty = distinctFilters.Any() ? new EESRequestFilter { In = distinctFilters } : null;
            var timePeriodProperty = distinctTimePeriods.Any() ? new EESRequestTimePeriods { In = distinctTimePeriods } : null;


            var inputModel = new EESRequestModel
            {
                Indicators = inputMapped.Select(x => x.IndicatorId).Distinct(),
                IsDebug = false,
                Criteria = new EESRequestCriteriaGrouping
                {
                    CriteriaAnd =
                    [
                        new EESRequestFacets
                            {
                                Filters = filterProperty,
                                Locations = EESTransformations.FormatLocations(configurationMapping, ids),
                                TimePeriods = timePeriodProperty,
                                GeographicLevels = new EESRequestFilter{
                                    Equal = configurationMapping.FilterIdType
                                }
                            }
                    ]
                }
            };

            var doAction = await _client.GetDataQuery(configurationMapping.PublicationId, configurationMapping.CurrentMajorVersion, inputModel, ct);

            var flattenedValues = EESTransformations.ParseResponseValues(configurationMapping, doAction);

            var modelsBySch = flattenedValues
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(
                    group =>
                    {
                        var model = new T();
                        EESTransformations.ApplyFromEes(model, group, group.Key);

                        var idProperty = typeof(T).GetProperty("Id");
                        if (idProperty?.CanWrite == true && idProperty.PropertyType == typeof(string))
                        {
                            var mappedId = group.Key;
                            if (lookupService?.TryGetById(group.Key, out var lookup) == true && lookup != null)
                            {
                                mappedId = lookup.Value;
                            }

                            idProperty.SetValue(model, mappedId);
                        }

                        return model;
                    });

            return modelsBySch;
        }

        public async Task<EESResponseModel> GetDataSlim<T>(string[] ids, EESRequestFilter? overrideFilter = null, CancellationToken ct = default) where T : class, new()
        {
            var configurationType = _mappingTypeResolver(typeof(T));

            var configurationMapping = _mappingResolver(configurationType) ?? throw new ArgumentException($"No mapping found for {configurationType}", nameof(configurationType));

            var inputMapped = EESTransformations.GetInputMap<T>();

            var distinctFilters = inputMapped.SelectMany(x => x.Filters).Distinct();
            var distinctTimePeriods = inputMapped.Select(x => x.TimePeriod).Distinct().Select(x => new EESRequestTimePeriod { Period = x, Code = EESConstants.YearIdentifier });

            var filterProperty = overrideFilter ?? (distinctFilters.Any() ? new EESRequestFilter { In = distinctFilters } : null);
            var timePeriodProperty = distinctTimePeriods.Any() ? new EESRequestTimePeriods { In = distinctTimePeriods } : null;


            var inputModel = new EESRequestModel
            {
                Indicators = inputMapped.Select(x => x.IndicatorId).Distinct(),
                IsDebug = false,
                Criteria = new EESRequestCriteriaGrouping
                {
                    CriteriaAnd =
                    [
                        new EESRequestFacets
                            {
                                Filters = filterProperty,
                                Locations = EESTransformations.FormatLocations(configurationMapping, ids),
                                TimePeriods = timePeriodProperty,
                                GeographicLevels = new EESRequestFilter{
                                    Equal = configurationMapping.FilterIdType
                                }
                            }
                    ]
                }
            };

            var doAction = await _client.GetDataQuery(configurationMapping.PublicationId, configurationMapping.CurrentMajorVersion, inputModel, ct);
            return doAction;

        }

        public async Task<EESMetadataModel> GetMetadataModel(EESMappingType mappingType)
        {
            var configurationMapping = _mappingResolver(mappingType) ?? throw new ArgumentException($"No mapping found for {mappingType}", nameof(mappingType));
            var result = await _client.GetMetadata(configurationMapping.PublicationId, configurationMapping.CurrentMajorVersion);
            return result;
        }
    }
}
