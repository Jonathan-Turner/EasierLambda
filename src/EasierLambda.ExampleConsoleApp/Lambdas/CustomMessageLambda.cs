using EasierLambda.Lib.Features.Lambdas;
using Microsoft.Extensions.Logging;
using EasierLambda.ExampleConsoleApp.Startup;
using EasierLambda.ExampleConsoleApp.Payloads;

namespace EasierLambda.ExampleConsoleApp.Lambdas;

public class CustomMessageLambda : JsonLambda<StringPayloadExample>
{
    public CustomMessageLambda()
    {
        var serviceProvider = LambdaConfiguration.Initialize();
        InjectProperties(serviceProvider);
    }

    public override Task ProcessMessageAsync(StringPayloadExample payload)
    {
        Logger.LogInformation("Custom Message: {Message}", payload.Message);

        return Task.CompletedTask;
    }
}
