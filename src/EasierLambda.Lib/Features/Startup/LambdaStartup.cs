using EasierLambda.Lib.Features.AWSServices;
using Microsoft.Extensions.DependencyInjection;

namespace EasierLambda.Lib.Features.Startup;

public static class LambdaStartup
{
    public static IServiceCollection AddEasierLambdaLib(this IServiceCollection services)
    {
        services.AddLogging();
        services.AddTransient<IMessageQueueService, MessageQueueService>();
        services.AddTransient<IS3Service, S3Service>();

        return services;
    }
}
