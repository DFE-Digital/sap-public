using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using SAPPub.Core.Interfaces.Repositories;
using SAPPub.Core.Interfaces.Repositories.Generic;
using SAPPub.Core.Interfaces.Repositories.KS4.Performance;
using SAPPub.Core.Interfaces.Services.Search;
using SAPPub.Core.Services.Search;
using SAPPub.Core.Interfaces.Services.Overview;
using SAPPub.Infrastructure.Repositories.KS4.Performance;
using SAPPub.Web.Tests;

namespace SAPPub.Web.Tests.UI.Infrastructure;

public class TestWebApplicationFactory(bool enableOverview = true) : WebApplicationFactory<Program>
{
    private IHost? _host;
    public IConfiguration Configuration { get; private set; } = null!;
    private readonly static string EnvironmentName = "Testing";
    private static string? _cachedWebProjectPath;
    private readonly bool _enableOverview = enableOverview;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        
        builder.UseUrls("http://127.0.0.1:0", "https://127.0.0.1:0");
        builder.UseEnvironment(EnvironmentName);

        // Set content root to web project so static files (wwwroot) are found
        var webProjectPath = GetWebProjectPath();
        builder.UseContentRoot(webProjectPath);
        builder.UseWebRoot(Path.Combine(webProjectPath, "wwwroot"));

        var testDataFilePath = GetTestDataFilePath();
        var configurationValues = CreateConfigurationValues(testDataFilePath);
        Configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{EnvironmentName}.json", optional: true)
            .AddInMemoryCollection(configurationValues)
            .Build();


        builder
            .UseConfiguration(Configuration)
            .ConfigureAppConfiguration((context, configurationBuilder) =>
            {
                // Real application configuration
                configurationBuilder.AddJsonFile("appsettings.json", optional: false);
                configurationBuilder.AddJsonFile(
                    $"appsettings.{context.HostingEnvironment.EnvironmentName}.json",
                    optional: true);

                // Override with test values
                configurationBuilder.AddInMemoryCollection(configurationValues);

            })
            .ConfigureServices(services =>
            {
                services.RemoveAll(typeof(IGenericRepository<>));
                services.AddSingleton(typeof(IGenericRepository<>), typeof(FakeGenericRepository<>));

                services.RemoveAll<IEstablishmentPerformanceRepository>();
                services.AddTransient<IEstablishmentPerformanceRepository, EstablishmentPerformanceRepository>();

                services.RemoveAll<ILAPerformanceRepository>();
                services.AddTransient<ILAPerformanceRepository, LAPerformanceRepository>();

                services.RemoveAll<IEnglandPerformanceRepository>();
                services.AddTransient<IEnglandPerformanceRepository, EnglandPerformanceRepository>();

                services.RemoveAll<IEstablishmentLinksRepository>();
                services.AddSingleton<IEstablishmentLinksRepository, FakeEstablishmentLinksRepository>();
                services.RemoveAll<IEstablishmentRepository>();
                services.AddSingleton<IEstablishmentRepository, FakeEstablishmentRepository>();
                services.RemoveAll<IEstablishmentSearchRepository>();
                services.AddSingleton<IEstablishmentSearchRepository, FakeEstablishmentSearchRepository>();
                services.RemoveAll<IOverviewService>();
                services.AddSingleton<IOverviewService, FakeOverviewService>();
            });



    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Use web project path for content root (for static files)
        var webProjectPath = GetWebProjectPath();
        builder.UseContentRoot(webProjectPath);

        // Create the host for TestServer
        var testHost = builder.Build();

        // Modify the host builder to use Kestrel with correct content root
        builder.ConfigureWebHost(webHostBuilder =>
        {
            webHostBuilder.UseKestrel();
            webHostBuilder.UseContentRoot(webProjectPath);
            webHostBuilder.UseWebRoot(Path.Combine(webProjectPath, "wwwroot"));
        });

        // Create and start the Kestrel server
        _host = builder.Build();
        _host.Start();

        // Extract the selected dynamic port
        var server = _host.Services.GetRequiredService<IServer>();
        var addresses = server.Features.Get<IServerAddressesFeature>();

        ClientOptions.BaseAddress = addresses!.Addresses
            .Select(x => new Uri(x))
            .Last();

        LogStartupInfo(webProjectPath);

        testHost.Start();
        return testHost;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _host?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Path Resolution

    private static string GetWebProjectPath()
    {
        // Cache the path to avoid repeated file system walks
        if (_cachedWebProjectPath != null)
        {
            return _cachedWebProjectPath;
        }

        var currentDir = AppContext.BaseDirectory;
        var directory = new DirectoryInfo(currentDir);

        // Walk up to find solution root
        while (directory != null && !directory.GetFiles("*.sln").Any())
        {
            directory = directory.Parent;
        }

        if (directory == null)
        {
            throw new InvalidOperationException(
                $"Could not find solution root from {currentDir}");
        }

        // Find web project
        var possiblePaths = new[]
        {
            Path.Combine(directory.FullName, "SAPPub.Web"),
            Path.Combine(directory.FullName, "src", "SAPPub.Web"),
        };

        _cachedWebProjectPath = possiblePaths.FirstOrDefault(Directory.Exists)
            ?? throw new InvalidOperationException(
                $"Could not find SAPPub.Web. Searched: {string.Join(", ", possiblePaths)}");

        return _cachedWebProjectPath;
    }

    private static string GetTestDataFilePath()
    {
        // First try test project's TestData folder
        var testProjectPath = Path.Combine(
            AppContext.BaseDirectory,
            "UI",
            "TestData",
            "Establishments-UI-Test-Data.csv");

        if (File.Exists(testProjectPath))
        {
            return testProjectPath;
        }

        // Try web project's TestData folder
        var webProjectPath = Path.Combine(
            GetWebProjectPath(),
            "UI",
            "TestData",
            "Establishments-UI-Test-Data.csv");

        if (File.Exists(webProjectPath))
        {
            return webProjectPath;
        }

        throw new FileNotFoundException(
            $"Test data file not found. Searched:\n- {testProjectPath}\n- {webProjectPath}");
    }

    #endregion

    #region Configuration

    private Dictionary<string, string?> CreateConfigurationValues(string testDataFilePath)
    {
        return new Dictionary<string, string?>
        {
            { "Establishments:CsvPath", testDataFilePath },
            { "FeatureManagement:EstablishmentComparisonEnabled", "true" },
            { "FeatureManagement:EnableOverview", _enableOverview.ToString() }
        };
    }

    #endregion

    #region Logging

    private void LogStartupInfo(string webProjectPath)
    {
        var wwwrootPath = Path.Combine(webProjectPath, "wwwroot");
        var jsPath = Path.Combine(wwwrootPath, "js");

        if (Directory.Exists(jsPath))
        {
            var jsFiles = Directory.GetFiles(jsPath, "*.js", SearchOption.AllDirectories);
            // Check for key files
            var autocomplete = Path.Combine(jsPath, "accessible-autocomplete.min.js");
            var debounce = Path.Combine(jsPath, "lodash.debounce", "index.js");

        }
        else
        {
            Console.WriteLine($"❌ JS folder not found: {jsPath}");
        }
    }

    #endregion
}