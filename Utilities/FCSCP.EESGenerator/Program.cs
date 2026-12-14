using FCSCP.EESGenerator.Helpers;
using FCSCP.EESGenerator.Interfaces;
using FCSCP.Infrastructure.EES.Interfaces;
using FCSCP.Infrastructure.EES.Repositories.EES;
using FCSCP.Infrastructure.EES.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

internal class Program
{
    private async static Task Main()
    { 
        var serviceCollection = new ServiceCollection();

        serviceCollection.AddLogging(logging =>
        {
            logging.SetMinimumLevel(LogLevel.Debug);
        });
        serviceCollection.AddHttpClient<IEESClientRepository, EESClientRepository>();
        serviceCollection.AddTransient<IEESAPIService, EESAPIService>();
        serviceCollection.AddTransient<IModelGeneratorWrapper, ModelGeneratorWrapper>();

        using var serviceProvider = serviceCollection.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });

        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogDebug("Starting application");

        var eesAPI = serviceProvider.GetRequiredService<IEESAPIService>();

        IModelGeneratorWrapper wrapper = serviceProvider.GetRequiredService<IModelGeneratorWrapper>();

        await wrapper.GenerateAllModels();

        logger.LogDebug("All done!");
    }
}