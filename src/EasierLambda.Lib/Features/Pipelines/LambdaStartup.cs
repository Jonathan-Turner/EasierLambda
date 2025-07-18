using Microsoft.Extensions.DependencyInjection;

namespace EasierLambda.Lib.Features.Pipelines;

public static class LambdaStartup
{
    public static IServiceCollection AddEasierLambdaLib(this IServiceCollection services)
    {
        services.AddLogging();

        return services;
    }
}
