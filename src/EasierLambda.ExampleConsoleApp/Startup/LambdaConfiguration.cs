using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using EasierLambda.Lib.Features.Pipelines;
using EasierLambda.ExampleConsoleApp.Salutations;

namespace EasierLambda.ExampleConsoleApp.Startup;

public static class LambdaConfiguration
{
    private static IServiceProvider? _serviceProvider;

    public static IServiceProvider Initialize()
    {
        if (_serviceProvider != null) { return _serviceProvider; }

        var host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((hostingContext, config) =>
            {
                var env = hostingContext.HostingEnvironment;
                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                      .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true);
                config.AddEnvironmentVariables();
            })
            .ConfigureServices((context, services) =>
            {
                services.AddEasierLambdaLib();
                services.AddSingleton<ISalutationService, SalutationService>();
            })
            .Build();

        _serviceProvider = host.Services;
        return _serviceProvider;
    }
}
