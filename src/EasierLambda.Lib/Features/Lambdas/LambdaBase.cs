using EasierLambda.Lib.Features.Payloads;
using Microsoft.Extensions.Logging;
using EasierLambda.Lib.Features.Startup;

namespace EasierLambda.Lib.Features.Lambdas;

public abstract class LambdaBase<TPayload> : ILambda
    where TPayload : LambdaPayloadBase
{
    protected static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    protected string XrayTraceId = Environment.GetEnvironmentVariable("_X_AMZN_TRACE_ID")
        ?? Guid.NewGuid().ToString();

    [Inject]
    public required ILogger Logger { get; set; }

    protected void InjectProperties(IServiceProvider serviceProvider)
    {
        var properties = GetType()
            .GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
            .Where(property => property.CanWrite && property.GetCustomAttributes(typeof(InjectAttribute), true).Length != 0);

        foreach (var prop in properties)
        {
            object? service = null;
            if (prop.PropertyType == typeof(ILogger))
            {
                var loggerType = typeof(ILogger<>).MakeGenericType(GetType());
                service = serviceProvider.GetService(loggerType);
            }
            else
            {
                service = serviceProvider.GetService(prop.PropertyType);
            }

            if (service == null)
            {
                throw new InvalidOperationException(
                    $"Service of type '{prop.PropertyType.Name}' not found for property '{prop.Name}' " +
                    $"in instance of '{GetType().Name}'."
                );
            }

            prop.SetValue(this, service);
        }
    }

    public abstract LambdaType LambdaType { get; }

    public abstract Task ProcessMessageAsync(TPayload payload);
}
