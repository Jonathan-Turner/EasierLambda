using EasierLambda.Lib.Features.Lambdas;
using EasierLambda.Lib.Tests.Features.Payloads;

namespace EasierLambda.Lib.Tests.Features.Lambdas;

public class TestSQSFromS3Lambda : SQSFromS3Lambda<TestPayload>
{
    public override Task ProcessMessageAsync(TestPayload payload) => Task.CompletedTask;

    protected override TestPayload MapFileContentsToPayload(string fileContents, string fileName)
    {
        return new TestPayload { RequiredValue = int.Parse(fileContents) };
    }

    public async Task HandleSQSLambdaEventAsync()
    {
        // Simulate asynchronous work
        await Task.Delay(1);

        // Implementation for handling SQS Lambda event
    }
}
