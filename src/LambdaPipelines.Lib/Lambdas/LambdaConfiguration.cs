using Amazon.SQS;
using Amazon.S3;
using Amazon.Extensions.NETCore.Setup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OMSIntegration.Lib.AdBase;
using OMSIntegration.Lib.Hubspot;
using OMSIntegration.Lib.MessageQueue;
using OMSIntegration.Lib.S3;
using Amazon;
using OMSIntegration.Lib.Phoenix;
using Amazon.XRay.Recorder.Core;
using Amazon.XRay.Recorder.Handlers.AwsSdk;
using Amazon.XRay.Recorder.Handlers.System.Net;

namespace OMSIntegration.Lib.Lambdas;

public static class LambdaConfiguration
{
    public static void ConfigureServices(string environment, IServiceCollection services)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging(builder =>
        {
            builder.AddConsole();
        });

        ConfigureAWS(configuration, services, environment);

        services.AddOptions<HubspotOptions>()
            .Bind(configuration.GetSection("Hubspot"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<HubspotBackupOptions>()
            .Bind(configuration.GetSection("HubspotBackup"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<AdBaseOptions>()
            .Bind(configuration.GetSection("AdBase"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<PhoenixOptions>()
            .Bind(configuration.GetSection("Phoenix"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient<IHubspotService, HubspotService>()
            .ConfigurePrimaryHttpMessageHandler(() =>
                new HttpClientXRayTracingHandler(new HttpClientHandler())
            );

        services.AddTransient<AdBaseService>();

        services.AddSingleton<IMessageQueueService, MessageQueueService>();
        services.AddTransient<IHubspotAdBaseMapper, HubspotAdBaseMapper>();

        services.AddTransient<IHubspotPhoenixMapper, HubspotPhoenixMapper>();
        services.AddTransient<PhoenixRepository>();

        services.AddTransient<IS3Service, S3Service>();
    }

    private static void ConfigureAWS(IConfiguration configuration, IServiceCollection services, string environment)
    {
        // Register AWS X-Ray
        AWSXRayRecorder.InitializeInstance();
        AWSSDKHandler.RegisterXRayForAllServices();

        var awsOptions = configuration.GetAWSOptions();
        awsOptions.Credentials = new Amazon.Runtime.BasicAWSCredentials(
            configuration["AWS:AccessKey"],
            configuration["AWS:SecretKey"]
        );
        services.AddDefaultAWSOptions(awsOptions);

        services.AddAWSService<IAmazonSQS>();

        services.AddSingleton<IAmazonS3>(sp =>
        {
            // Use custom config for localdev/docker, default for others
            if (environment == "localdev" || environment == "docker")
            {
                var region = configuration["AWS:Region"];
                if (!bool.TryParse(configuration["AWS:UseHttp"], out var useHttp))
                {
                    throw new InvalidOperationException("Invalid or missing configuration value for 'AWS:UseHttp'. Expected a boolean value.");
                }

                if (!bool.TryParse(configuration["AWS:ForcePathStyle"], out var forcePathStyle))
                {
                    throw new InvalidOperationException("Invalid or missing configuration value for 'AWS:ForcePathStyle'. Expected a boolean value.");
                }

                return new AmazonS3Client(
                    new Amazon.Runtime.BasicAWSCredentials(
                        configuration["AWS:AccessKey"],
                        configuration["AWS:SecretKey"]
                    ),
                    new AmazonS3Config
                    {
                        RegionEndpoint = RegionEndpoint.GetBySystemName(region),
                        UseHttp = useHttp,
                        ForcePathStyle = forcePathStyle,
                        ServiceURL = configuration["AWS:ServiceURL"],
                    });
            }
            else
            {
                // Real AWS Lambda or other environments
                return new AmazonS3Client();
            }
        });
    }
}
