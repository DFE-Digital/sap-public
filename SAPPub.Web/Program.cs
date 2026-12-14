using Dfe.Analytics;
using Dfe.Analytics.AspNetCore;
using GovUk.Frontend.AspNetCore;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.FeatureManagement;
using Notify.Client;
using Notify.Interfaces;
using Npgsql;
using SAPPub.Core.Interfaces.Services;
using SAPPub.Infrastructure.PostcodeLookup;
using SAPPub.Web.Areas.Profiles.Filters;
using SAPPub.Web.Helpers;
using SAPPub.Web.Middleware;
using SAPPub.Web.Models.Config;
using SAPPub.Web.Setup;
using Serilog;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using static SAPPub.Web.Middleware.DependenciesExtensions;

namespace SAPPub.Web;

public partial class Program
{
    [ExcludeFromCodeCoverage]
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Host.UseSerilog((ctx, config) => config.ReadFrom.Configuration(ctx.Configuration));
        var sentryDsn = builder.Configuration["Sentry:Dsn"];
        if (sentryDsn is not null)
        {
            builder.WebHost.UseSentry(sentryDsn);
        }

        builder.Services.Configure<AnalyticsOptions>(builder.Configuration.GetSection("Analytics"));
        builder.Services.Configure<GatewayOptions>(builder.Configuration.GetSection("Gateway"));
        builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
        builder.Services.Configure<UrlLinksOptions>(builder.Configuration.GetSection("UrlLinks"));

        var enableGateway = builder.Configuration.GetValue<bool>("Gateway:Enabled");
        var emailAPIKey = builder.Configuration.GetValue<string>("Email:ApiKey");

        builder.Services.AddHttpClient<IPostcodeLookupService, PostcodeLookupService>();
        builder.Services.AddGovUkFrontend(options =>
        {
            options.GetCspNonceForRequest = context =>
            {
                return CSPHelper.RandomCharacters;
            };
        });

        // Single, consolidated controllers registration
        builder.Services.AddControllers(options =>
            {
                options.Filters.Add<DfEAnalyticsAddPhaseTagFilter>();
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
            });

        // Add Razor pages separately if needed
        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
        }
        else
        {
            builder.Services.AddRazorPages();
        }

        // View configuration
        builder.Services.Configure<RazorViewEngineOptions>(options =>
        {
            options.ViewLocationFormats.Add("/{0}.cshtml");
        });

        builder.Services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("en-GB");
            options.SupportedCultures = new List<CultureInfo> { new CultureInfo("en-GB") };
            options.RequestCultureProviders.Clear();
        });

        builder.Services.AddHealthChecks();

        // Data protection
        builder.AddDataProtectionServices();

        if (builder.Environment.IsProduction())
        {
            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.All;
            });
        }

        // Database connection configuration
        var connectionString = builder.Configuration.GetConnectionString("PostgresConnectionString");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            // Only required for real runtime environments
            if (builder.Environment.IsDevelopment() || builder.Environment.IsProduction() || builder.Environment.IsStaging())
                throw new InvalidOperationException("Connection string 'PostgresConnectionString' is not configured.");

            // For Testing/UITests: use a harmless dummy so nothing accidentally connects
            connectionString = "Host=127.0.0.1;Port=1;Database=x;Username=x;Password=x;Timeout=1;Command Timeout=1";
        }

        builder.Services.AddSingleton<NpgsqlDataSource>(_ => NpgsqlDataSource.Create(connectionString));

        // Big Query client configuration
        builder.Services.AddDfeAnalytics().AddAspNetCoreIntegration(options =>
        {
            options.RequestFilter = ctx =>
                ctx.Request.Path != "/healthcheck" && ctx.Request.Path != "/health";
        });

        //Email config
        builder.Services.AddScoped<INotificationClient>((sp) => new NotificationClient(emailAPIKey));

        builder.Services.AddDependencies(builder.Environment, builder.Configuration);

        // Add custom error handler for NotFoundExceptions
        if (!builder.Environment.IsDevelopment())
        {
            builder.Services.AddExceptionHandler<NotFoundExceptionHandler>();
        }

        // Add context accessor abstraction so we can access cookies outside of controllers
        builder.Services.AddHttpContextAccessor();

        // Add feature management abilility
        builder.Services.AddFeatureManagement();

        // Add caching
        builder.Services.AddSingleton<MyMemoryCache>();

        builder.Services.AddDistributedPostgresCache(options => {
            options.ConnectionString = connectionString;
            options.SchemaName = builder.Configuration.GetValue<string>("PostgresCache:SchemaName", "public");
            options.TableName = builder.Configuration.GetValue<string>("PostgresCache:TableName", "cache");
            options.CreateIfNotExists = builder.Configuration.GetValue<bool>("PostgresCache:CreateIfNotExists", true);
            options.UseWAL = builder.Configuration.GetValue<bool>("PostgresCache:UseWAL", false);

            var expirationInterval = builder.Configuration.GetValue<string>("PostgresCache:ExpiredItemsDeletionInterval");
            if (!string.IsNullOrEmpty(expirationInterval) && TimeSpan.TryParse(expirationInterval, out var interval))
            {
                options.ExpiredItemsDeletionInterval = interval; // How often background process deletes expired items from the cache table.
            }

            var slidingExpiration = builder.Configuration.GetValue<string>("PostgresCache:DefaultSlidingExpiration");
            if (!string.IsNullOrEmpty(slidingExpiration) && TimeSpan.TryParse(slidingExpiration, out var sliding))
            {
                options.DefaultSlidingExpiration = sliding; // Default sliding expiration for cache items. If not set, items will not have sliding expiration.
            }

        });

        builder.Services.AddHybridCache(options =>
        {
            var hybridLocalCacheExpiration = builder.Configuration.GetValue<string>("HybridCache:LocalCacheExpiration");

            var localCacheExpiration = TimeSpan.FromMinutes(5);
            if (!string.IsNullOrWhiteSpace(hybridLocalCacheExpiration)
                && TimeSpan.TryParse(hybridLocalCacheExpiration, out var parsedLocalCacheExpiration))
            {
                localCacheExpiration = parsedLocalCacheExpiration; // How long items will be cached in the local memory cache before they are considered expired.
            }

            options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                LocalCacheExpiration = localCacheExpiration
            };
        });

        var app = builder.Build();

        // Confiure DFE analytics first, so that it can capture all requests, including errors
        if (!builder.Environment.IsEnvironment("Testing") && !builder.Environment.IsEnvironment("UITests") && !builder.Environment.IsEnvironment("Development"))
        {
            app.UseDfeAnalytics();
        }

        app.UseStatusCodePagesWithReExecute("/Error/{0}");

        //Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage(new DeveloperExceptionPageOptions { SourceCodeLineCount = 1 });
        }
        else
        {
            app.UseExceptionHandler("/Error/500");
            app.UseHsts();
        }

        // Security headers middleware - MUST come before static files
        app.UseSecurityHeaders();

        app.UseHttpsRedirection();

        // Configure MIME types
        var provider = new FileExtensionContentTypeProvider();
        provider.Mappings[".css"] = "text/css";
        provider.Mappings[".js"] = "application/javascript";
        provider.Mappings[".mjs"] = "application/javascript";

        // Log wwwroot contents on startup for debugging
        var wwwrootPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot");
        if (Directory.Exists(wwwrootPath))
        {
            Console.WriteLine($"=== wwwroot exists at: {wwwrootPath} ===");
            var files = Directory.GetFiles(wwwrootPath, "*.*", SearchOption.AllDirectories)
                .Take(20)
                .Select(f => f.Replace(wwwrootPath, ""));
            Console.WriteLine("Sample files:");
            foreach (var file in files)
            {
                Console.WriteLine($"  {file}");
            }
        }
        else
        {
            Console.WriteLine($"WARNING: wwwroot directory not found at {wwwrootPath}");
        }

        app.UseStaticFiles(new StaticFileOptions
        {
            ContentTypeProvider = provider,
            OnPrepareResponse = ctx =>
            {
                var path = ctx.Context.Request.Path.Value;
                var contentType = ctx.Context.Response.ContentType;
                Console.WriteLine($"Static file request: {path} -> {contentType ?? "NO CONTENT TYPE"}");

                if (string.IsNullOrEmpty(contentType))
                {
                    var ext = Path.GetExtension(path);
                    Console.WriteLine($"  WARNING: No content type for extension: {ext}");
                }
            }
        });

        app.UseRouting();
        app.UseGovUkFrontend();

        app.MapControllers();
        app.MapRazorPages();


        app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        // Health check endpoints for AKS
        app.MapHealthChecks("/healthcheck");

        app.Run();
    }
}