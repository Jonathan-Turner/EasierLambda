using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OMSIntegration.Lib.Payloads;

namespace OMSIntegration.Lib.Lambdas;

public abstract class LambdaBase<TPayload> : ILambda
    where TPayload : LambdaPayloadBase
{
    private readonly IServiceProvider _serviceProvider;

    private static readonly string _environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")?.ToLower() ??
        throw new InvalidOperationException("ASPNETCORE_ENVIRONMENT is not set or is null.");

    public ILogger<LambdaBase<TPayload>> Logger;

    protected LambdaBase(ILogger<LambdaBase<TPayload>>? logger = null)
    {
        var serviceCollection = new ServiceCollection();
        LambdaConfiguration.ConfigureServices(_environment, serviceCollection);
        _serviceProvider = serviceCollection.BuildServiceProvider();

        Logger = logger ?? _serviceProvider.GetRequiredService<ILogger<LambdaBase<TPayload>>>();
    }

    public T ResolveService<T>() where T : notnull => _serviceProvider.GetRequiredService<T>();

    public abstract LambdaType LambdaType { get; }

    public abstract Task ProcessMessageAsync(TPayload payload);
}
