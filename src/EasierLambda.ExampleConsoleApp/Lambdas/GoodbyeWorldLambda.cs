using EasierLambda.Lib.Features.Lambdas;
using EasierLambda.Lib.Features.Payloads;
using EasierLambda.ExampleConsoleApp.Salutations;
using EasierLambda.Lib.Features.Pipelines;
using Microsoft.Extensions.Logging;
using EasierLambda.ExampleConsoleApp.Startup;

namespace EasierLambda.ExampleConsoleApp.Lambdas;

public class GoodbyeWorldLambda : JsonLambda<EmptyPayload>
{
    [Inject]
    public ISalutationService SaltuationService { get; set; }

    public GoodbyeWorldLambda()
    {
        var serviceProvider = LambdaConfiguration.Initialize();
        InjectProperties(serviceProvider);

        if (SaltuationService == null) { throw new InvalidOperationException("SaltuationService must be injected."); }
    }

    public override Task ProcessMessageAsync(EmptyPayload payload)
    {
        var goodbyeMessage = SaltuationService.GetFarewell();
        Logger.LogInformation("Goodbye World! {Goodbye}", goodbyeMessage);

        return Task.CompletedTask;
    }
}
