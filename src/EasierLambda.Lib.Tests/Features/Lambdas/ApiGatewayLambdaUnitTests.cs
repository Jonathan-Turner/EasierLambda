using System.Text.Json.Nodes;
using Amazon.Lambda.APIGatewayEvents;
using EasierLambda.Lib.Tests.Features.Payloads;
using Microsoft.Extensions.Logging;

namespace EasierLambda.Lib.Tests.Features.Lambdas;

public class ApiGatewayLambdaUnitTests
{
    private TestApiGatewayLambda _lambda = null!;
    private APIGatewayProxyRequest _validRequest = null!;
    private APIGatewayProxyRequest _invalidRequest = null!;
    private APIGatewayProxyResponse _response = null!;

    public ApiGatewayLambdaUnitTests()
    {
        var logger = Substitute.For<ILogger>();
        _lambda = new TestApiGatewayLambda
        {
            Logger = logger,
        };

        _validRequest = new APIGatewayProxyRequest
        {
            Body = JsonSerializer.Serialize(new TestPayload { RequiredValue = 42 })
        };

        _invalidRequest = new APIGatewayProxyRequest
        {
            Body = JsonSerializer.Serialize(new TestPayload { RequiredValue = 0 })
        };
    }

    [Fact]
    public async Task Process_ValidPayload_Returns200()
    {
        _response = await _lambda.HandleApiGatewayLambdaEventAsync(_validRequest);
        _response.StatusCode.ShouldBe(200);
        _response.Body.ShouldBe("Success");
    }

    [Fact]
    public async Task Process_InvalidPayload_Returns400()
    {
        _response = await _lambda.HandleApiGatewayLambdaEventAsync(_invalidRequest);
        _response.StatusCode.ShouldBe(400);
        _response.Body.ShouldContain("Validation Error: Payload validation failed: RequiredValue must be greater than 0.");
    }

    [Fact]
    public async Task Process_UnhandledException_Returns500()
    {
        // Have to set logger again because we're overriding the lambda from the constructor
        _lambda = Substitute.For<TestApiGatewayLambda>();
        _lambda.Logger = Substitute.For<ILogger>();

        _lambda.When(x => x.ProcessMessageAsync(Arg.Any<TestPayload>()))
            .Do(x => throw new InvalidOperationException("Simulated unhandled exception"));

        _response = await _lambda.HandleApiGatewayLambdaEventAsync(_validRequest);
        _response.StatusCode.ShouldBe(500);
        _response.Body.ShouldContain("Unexpected error");
    }

    [Fact]
    public void UpdatePayload_WithQueryStringParameters_UpdatesPayload()
    {
        var payloadObject = JsonSerializer.Deserialize<JsonObject>(_validRequest.Body)
            ?? throw new InvalidOperationException("Payload deserialization resulted in a null object.");

        _lambda.UpdatePayloadWithQueryStringParameters(payloadObject, new Dictionary<string, string>
        {
            { "key1", "value1" },
            { "key2", "value2" }
        });

        payloadObject["key1"]?.ToString().ShouldBe("value1");
        payloadObject["key2"]?.ToString().ShouldBe("value2");
    }

    [Fact]
    public void UpdatePayload_WithNullQueryStringParameters_DoesNotModifyPayload()
    {
        var originalPayload = _validRequest.Body;

        var payloadObject = JsonSerializer.Deserialize<JsonObject>(_validRequest.Body)
            ?? throw new InvalidOperationException("Payload deserialization resulted in a null object.");

        _lambda.UpdatePayloadWithQueryStringParameters(payloadObject, null);
        payloadObject.ToJsonString().ShouldBe(originalPayload);
    }

    [Fact]
    public void UpdatePayload_WithEmptyQueryStringParameters_DoesNotModifyPayload()
    {
        var originalPayload = _validRequest.Body;

        var payloadObject = JsonSerializer.Deserialize<JsonObject>(_validRequest.Body)
            ?? throw new InvalidOperationException("Payload deserialization resulted in a null object.");

        _lambda.UpdatePayloadWithQueryStringParameters(payloadObject, new Dictionary<string, string>());
        payloadObject.ToJsonString().ShouldBe(originalPayload);
    }

    [Fact]
    public void UpdatePayload_WithMatchingQueryStringParameters_OverwritesPayloadProperties()
    {
        var payloadObject = JsonSerializer.Deserialize<JsonObject>(_validRequest.Body)
            ?? throw new InvalidOperationException("Payload deserialization resulted in a null object.");

        _lambda.UpdatePayloadWithQueryStringParameters(payloadObject, new Dictionary<string, string>
        {
            { "RequiredValue", "100" },
            { "OptionalValue", "OverwrittenOptional" }
        });

        payloadObject["RequiredValue"]?.ToString().ShouldBe("100");
        payloadObject["OptionalValue"]?.ToString().ShouldBe("OverwrittenOptional");
    }
}
