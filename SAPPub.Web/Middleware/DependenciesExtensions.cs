using Dapper;
using FCSCP.Infrastructure.EES.Helpers;
using FCSCP.Infrastructure.EES.Interfaces;
using FCSCP.Infrastructure.EES.Repositories;
using FCSCP.Infrastructure.EES.Repositories.EES;
using FCSCP.Infrastructure.EES.Services;
using SAPPub.Core.Interfaces.Repositories;
using SAPPub.Core.Interfaces.Repositories.Destinations;
using SAPPub.Core.Interfaces.Repositories.Gateway;
using SAPPub.Core.Interfaces.Repositories.Generic;
using SAPPub.Core.Interfaces.Repositories.KS4.Absence;
using SAPPub.Core.Interfaces.Repositories.KS4.Performance;
using SAPPub.Core.Interfaces.Repositories.Overview;
using SAPPub.Core.Interfaces.Repositories.Performance;
using SAPPub.Core.Interfaces.Repositories.SubjectEntries;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Core.Interfaces.Services.Gateway;
using SAPPub.Core.Interfaces.Services.KS4.AboutSchool;
using SAPPub.Core.Interfaces.Services.KS4.Absence;
using SAPPub.Core.Interfaces.Services.KS4.Admissions;
using SAPPub.Core.Interfaces.Services.KS4.Attendance;
using SAPPub.Core.Interfaces.Services.KS4.Destinations;
using SAPPub.Core.Interfaces.Services.KS4.Performance;
using SAPPub.Core.Interfaces.Services.Overview;
using SAPPub.Core.Interfaces.Services.Performance;
using SAPPub.Core.Interfaces.Services.Search;
using SAPPub.Core.Services;
using SAPPub.Core.Services.Gateway;
using SAPPub.Core.Services.KS4.AboutSchool;
using SAPPub.Core.Services.KS4.Absence;
using SAPPub.Core.Services.KS4.Admissions;
using SAPPub.Core.Services.KS4.Destinations;
using SAPPub.Core.Services.KS4.Performance;
using SAPPub.Core.Services.Overview;
using SAPPub.Core.Services.Performance;
using SAPPub.Core.Services.Search;
using SAPPub.Infrastructure.Mapping.ValueCodes;
using SAPPub.Infrastructure.PostgresSearch;
using SAPPub.Infrastructure.Repositories;
using SAPPub.Infrastructure.Repositories.Destinations;
using SAPPub.Infrastructure.Repositories.Gateway;
using SAPPub.Infrastructure.Repositories.Generic;
using SAPPub.Infrastructure.Repositories.KS4.Absence;
using SAPPub.Infrastructure.Repositories.KS4.Performance;
using SAPPub.Infrastructure.Repositories.Overview;
using SAPPub.Infrastructure.Repositories.Performance;
using SAPPub.Web.Areas.Compare.Filters;
using SAPPub.Web.Areas.Profiles.Filters;
using SAPPub.Web.ViewComponents.SchoolProfilePagination;
using System.Net;

namespace SAPPub.Web.Middleware
{
    public static class DependenciesExtensions
    {
        private static int _dapperConfigured;

        public static void AddDependencies(this IServiceCollection services, IHostEnvironment env, IConfiguration cfg)
        {
            var useLocal = cfg.GetValue<bool>("UseLocalDataSource");

            // Core repos/services
            if (useLocal)
            {
                services.AddTransient(typeof(IGenericRepository<>), typeof(JSONRepository<>));
                services.AddTransient<IEstablishmentSearchRepository, EstablishmentSimpleSearchRepository>();
                services.AddTransient<IOverviewRepository, OverviewSimpleRepository>();
            }
            else
            {
                services.AddTransient(typeof(IGenericRepository<>), typeof(DapperRepository<>));
                services.AddTransient<IEstablishmentSearchRepository, EstablishmentSearchRepository>();
                services.AddTransient<IOverviewRepository, OverviewRepository>();
            }

            services.AddHttpClient<IEESClientRepository, EESClientRepository>();
            services.AddTransient<IEESAPIService, EESAPIService>();
            services.AddTransient<IFileHelper, FileHelper>();

            services.AddTransient<IOverviewService, OverviewService>();

            services.AddTransient<IEstablishmentRepository, EstablishmentRepository>();
            services.AddTransient<IEstablishmentService, EstablishmentService>();

            services.AddTransient<IEstablishmentLinksRepository, EstablishmentLinksRepository>();

            services.AddTransient<IEstablishmentPerformanceRepository, KS4PerformanceRepository>();
            services.AddTransient<IEstablishmentPerformanceService, EstablishmentPerformanceService>();

            services.AddTransient<IKS4DestinationsRepository, KS4DestinationsRepository>();
            services.AddTransient<IKS5DestinationsRepository, KS5DestinationsRepository>();

            services.AddTransient<IEstablishmentAbsenceRepository, EstablishmentAbsenceRepository>();
            services.AddTransient<IEstablishmentAbsenceService, EstablishmentAbsenceService>();

            services.AddTransient<ILAPerformanceRepository, KS4PerformanceRepository>();
            services.AddTransient<ILAPerformanceService, LAPerformanceService>();

            services.AddTransient<ILAAbsenceRepository, LAAbsenceRepository>();
            services.AddTransient<ILAAbsenceService, LAAbsenceService>();

            services.AddTransient<IEnglandPerformanceRepository, KS4PerformanceRepository>();
            services.AddTransient<IEnglandPerformanceService, EnglandPerformanceService>();

            services.AddTransient<IEnglandAbsenceRepository, EnglandAbsenceRepository>();
            services.AddTransient<IEnglandAbsenceService, EnglandAbsenceService>();

            services.AddTransient<IKS4EstablishmentSubjectEntriesRepository, FCSCP.Infrastructure.EES.Repositories.KS4EstablishmentSubjectEntriesRepository>();
            services.AddTransient<IKS4EstablishmentSubjectEntriesService, KS4EstablishmentSubjectEntriesService>();
            services.AddTransient<IKS5EstablishmentSubjectEntriesRepository, KS5EstablishmentSubjectEntriesRepository>();
            services.AddTransient<IKS5EstablishmentSubjectEntriesService, KS5EstablishmentSubjectEntriesService>();

            services.AddTransient<IAcademicPerformanceEnglishAndMathsResultsService, EnglishAndMathsResultsService>();
            services.AddTransient<IAttainmentAndProgressService, AttainmentAndProgressService>();

            services.AddTransient<IAdditionalMeasuresService, AdditionalMeasuresService>();

            services.AddTransient<IDestinationsService, DestinationsService>();
            services.AddTransient<IAdmissionsService, EstablishmentAdmissionsService>();
            services.AddTransient<IAboutSchoolService, AboutSchoolService>();
            services.AddTransient<ILaUrlsRepository, LaUrlsRepository>();
            services.AddTransient<IAttendanceService, AttendanceService>();

            services.AddTransient<ISchoolSearchIndexReader, PostgresSchoolSearchIndexReader>();
            services.AddTransient<ISchoolSearchService, SchoolSearchService>();
            services.AddTransient<ISearchVisibilityPolicy, FeatureFlagSearchVisibilityPolicy>();

            services.AddScoped<IEmailRepository, EmailRepository>();
            services.AddScoped<IEmailService, EmailService>();

            services.AddTransient<IGatewayLocalAuthorityRepository, GatewayLocalAuthorityRepository>();
            services.AddTransient<IGatewayLocalAuthorityService, GatewayLocalAuthorityService>();

            services.AddTransient<IGatewayUserAuditRepository, GatewayUserAuditRepository>();
            services.AddTransient<IGatewayUserAuditService, GatewayUserAuditService>();

            services.AddTransient<IGatewayUserRepository, GatewayUserRepository>();
            services.AddTransient<IGatewayUserService, GatewayUserService>();

            services.AddTransient<IGatewaySettingsService, GatewaySettingsService>();
            services.AddTransient<IGatewayUserLAService, GatewayUserLAService>();

            services.AddTransient<IMySchoolsListService, MySchoolsListService>();
            services.AddTransient<IEnglishAndMathsComparisionService, EnglishAndMathsComparisionService>();
            services.AddTransient<IDestinationsComparisonService, DestinationsComparisonService>();
            services.AddTransient<IAttainmentAndProgressComparisionService, AttainmentAndProgressComparisionService>();
            services.AddTransient<ILAService, LAService>();
            services.AddTransient<ISchoolLinksService, SchoolLinksService>();

            services.AddTransient<IKs5PerformanceRepository, KS5PerformanceRepository>();
            services.AddTransient<ILevel3QualificationsService, Level3QualificationsService>();
            services.AddTransient<ILevel2QualificationsService, Level2QualificationsService>();
            services.AddTransient<IEnglishAndMathsQualificationsService, EnglishAndMathsQualificationsService>();

            services.AddTransient<IKS2PerformanceRepository, KS2PerformanceRepository>();
            services.AddTransient<IKS2ScaledScoreService, KS2ScaledScoresService>();

            services.AddTransient<IKS2AdditionalMeasuresService,  KS2AdditionalMeasuresService>();
            services.AddTransient<IKS2MeetingOrExceedingStandardsService, KS2MeetingOrExceedingStandardsService>();
            services.AddTransient<IKS2PupilProgressService, KS2PupilProgressService>();
            services.AddSingleton<ITimeService, TimeService>();
            services.AddTransient<IAdmissionsContentService, AdmissionsContentService>();

            services.AddScoped<SecondaryComparisonQueryValidationFilter>();
            services.AddScoped<PrimaryQueryValidationFilter>();
            services.AddScoped<FEQueryValidationFilter>();
            services.AddScoped<DfEAnalyticsAddPhaseTagFilter>();

            // School profile pagination (stateless config-driven resolver)
            services.AddSingleton<ISitemapProvider, SchoolProfileSitemapProvider>();
            services.AddSingleton<ISchoolProfilePaginationResolver, SchoolProfilePaginationResolver>();

            // Mapper
            services.AddSingleton<ICodedValueMapper, ReflectionCodedValueMapper>();

            // Entity property walker
            services.AddSingleton<Core.ApplicationServices.IEntityPropertyService, Core.ApplicationServices.EntityPropertyService>();

            // Reason lookup (singleton)
            var reasonLookup = new ReasonCodeLookup(new Dictionary<string, string>
            {
                ["z"] = "Not applicable",
                ["c"] = "Redacted for confidentiality",
                ["x"] = "Not available",
                ["low"] = "positive % less than 0.5"
            });
            services.AddSingleton<IReasonCodeLookup>(reasonLookup);
            services.AddSingleton<CodedLightweightParser>();

            // Configure Dapper handlers once per process
            if (Interlocked.Exchange(ref _dapperConfigured, 1) == 0)
            {
                SqlMapper.AddTypeHandler(new CodedDoubleTypeHandler(reasonLookup));
                SqlMapper.AddTypeHandler(new CodedStringTypeHandler(reasonLookup));
            }
        }
    }
}
