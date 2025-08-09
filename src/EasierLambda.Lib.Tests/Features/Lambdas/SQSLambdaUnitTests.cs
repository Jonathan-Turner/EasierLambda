using Amazon.Lambda.SQSEvents;
using EasierLambda.Lib.Tests.Features.Payloads;
using Microsoft.Extensions.Logging;

namespace EasierLambda.Lib.Tests.Features.Lambdas;

public class SQSLambdaUnitTests
{
    private TestSQSLambda _lambda = null!;
    private SQSEvent _validSQSEvent = null!;
    private SQSEvent _invalidSQSEvent = null!;
    private SQSEvent _mixedSQSEvent = null!;

    public SQSLambdaUnitTests()
    {
        var logger = Substitute.For<ILogger>();
        _lambda = new TestSQSLambda
        {
            Logger = logger,
        };

        _validSQSEvent = new SQSEvent
        {
            Records =
            [
                new SQSEvent.SQSMessage
                {
                    MessageId = "1",
                    Body = JsonSerializer.Serialize(new TestPayload { RequiredValue = 42 })
                },
                new SQSEvent.SQSMessage
                {
                    MessageId = "2",
                    Body = JsonSerializer.Serialize(new TestPayload { RequiredValue = 100 })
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

    [Fact]
    public async Task GetEventPayload_ValidMessage_ReturnsPayload()
    {
        var message = _validSQSEvent.Records[0];
        var payloads = await _lambda.GetEventPayloadsAsync(message);

        payloads.Count().ShouldBe(1);
        payloads.First().RequiredValue.ShouldBe(42);
    }
}
