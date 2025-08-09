using Amazon.Lambda.SQSEvents;
using EasierLambda.Lib.Tests.Features.Payloads;
using Microsoft.Extensions.Logging;

namespace EasierLambda.Lib.Tests.Features.Lambdas;

public class SQSFromApiGatewayLambdaUnitTests
{
    private TestSQSFromApiGatewayLambda _lambda = null!;
    private SQSEvent _validSQSEvent = null!;
    private SQSEvent _invalidSQSEvent = null!;
    private SQSEvent _mixedSQSEvent = null!;

    public SQSFromApiGatewayLambdaUnitTests()
    {
        var logger = Substitute.For<ILogger>();
        _lambda = new TestSQSFromApiGatewayLambda
        {
            Logger = logger
        };

        _validSQSEvent = new SQSEvent
        {
            Records =
            [
                new SQSEvent.SQSMessage
                {
                    MessageId = "1",
                    Body = JsonSerializer.Serialize(new TestPayload { RequiredValue = 42 })
                }
            ]
        };

        _invalidSQSEvent = new SQSEvent
        {
            Records =
            [
                new SQSEvent.SQSMessage
                {
                    MessageId = "1",
                    Body = JsonSerializer.Serialize(new TestPayload { RequiredValue = 0 })
                }
            ]
        };

        _mixedSQSEvent = new SQSEvent
        {
            Records =
            [
                new SQSEvent.SQSMessage
                {
                    MessageId = "1",
                    Body = JsonSerializer.Serialize(new TestPayload { RequiredValue = 0 })
                },
                new SQSEvent.SQSMessage
                {
                    MessageId = "2",
                    Body = JsonSerializer.Serialize(new TestPayload { RequiredValue = 42 })
                }
            ]
        };
    }

    [Fact]
    public async Task Process_ValidSQSEvent_NoFailedItems()
    {
        var response = await _lambda.HandleSQSLambdaEventAsync(_validSQSEvent);
        response.BatchItemFailures.Count.ShouldBe(0);
    }

    [Fact]
    public async Task Process_InvalidSQSEvent_AllItemsFailed()
    {
        var response = await _lambda.HandleSQSLambdaEventAsync(_invalidSQSEvent);
        response.BatchItemFailures.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Process_MixedSQSEvent_OneFailedItem()
    {
        var response = await _lambda.HandleSQSLambdaEventAsync(_mixedSQSEvent);
        response.BatchItemFailures.Count.ShouldBe(1);
    }
}
