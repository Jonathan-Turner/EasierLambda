using EasierLambda.Lib.Features.Lambdas;
using EasierLambda.Lib.Features.Payloads;
using EasierLambda.ExampleConsoleApp.Salutations;
using EasierLambda.Lib.Features.Pipelines;
using Microsoft.Extensions.Logging;
using EasierLambda.ExampleConsoleApp.Startup;

namespace EasierLambda.ExampleConsoleApp.Lambdas;

public class HelloWorldLambda : JsonLambda<EmptyPayload>
{
    [Inject]
    public ISalutationService GreetingService { get; set; }

    public HelloWorldLambda()
    {
        var serviceProvider = LambdaConfiguration.Initialize();
        InjectProperties(serviceProvider);

        if (GreetingService == null) { throw new InvalidOperationException("GreetingService must be injected."); }
    }

    public override Task ProcessMessageAsync(EmptyPayload payload)
    {
        var greeting = GreetingService.GetGreeting();
        Logger.LogInformation("Hello World! {Greeting}", greeting);

        return Task.CompletedTask;
    }
}
