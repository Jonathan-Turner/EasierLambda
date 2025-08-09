using EasierLambda.Lib.Features.Lambdas;
using EasierLambda.Lib.Tests.Features.Payloads;

namespace EasierLambda.Lib.Tests.Features.Lambdas;

public class TestSQSFromApiGatewayLambda : SQSFromApiGatewayLambda<TestPayload>
{
    public override Task ProcessMessageAsync(TestPayload payload) => Task.CompletedTask;
}
