using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using EasierLambda.Lib.Tests.Features.Payloads;

namespace EasierLambda.Lib.Tests.Features.Lambdas;

public class JsonLambdaUnitTests
{
    private TestJsonLambda _lambda = null!;
    private JsonElement _validJsonEvent;
    private JsonElement _invalidJsonEvent;

    public JsonLambdaUnitTests()
    {
        var logger = Substitute.For<ILogger>();
        _lambda = new TestJsonLambda
        {
            Logger = logger,
        };

        _validJsonEvent = JsonSerializer.Deserialize<JsonElement>(
            JsonSerializer.Serialize(new TestPayload { RequiredValue = 42 })
        );

        _invalidJsonEvent = JsonSerializer.Deserialize<JsonElement>(
            JsonSerializer.Serialize(new TestPayload { RequiredValue = 0 })
        );
    }

    [Fact]
    public async Task Process_ValidJsonEvent_NoExceptionThrown()
    {
        await Should.NotThrowAsync(async () =>
        {
            await _lambda.HandleJsonLambdaEventAsync(_validJsonEvent);
        });
    }

    [Fact]
    public async Task Process_InvalidJsonEvent_ThrowsValidationException()
    {
        var exception = await Should.ThrowAsync<ValidationException>(async () =>
        {
            await _lambda.HandleJsonLambdaEventAsync(_invalidJsonEvent);
        });

        exception.Message.ShouldBe("Payload validation failed: RequiredValue must be greater than 0.");
    }
}
