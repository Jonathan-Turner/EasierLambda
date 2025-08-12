using System.Text.Json;
using Microsoft.Extensions.Logging;
using OMSIntegration.Lib.Payloads;

namespace OMSIntegration.Lib.Lambdas;

public abstract class JsonLambda<TPayload> : LambdaBase<TPayload>
    where TPayload : LambdaPayloadBase
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public override LambdaType LambdaType => LambdaType.Json;

    // Lambda Function entry point
    public async Task HandleJsonLambdaEventAsync(JsonElement lambdaEvent)
    {
        var serializedPayload = JsonSerializer.Serialize(lambdaEvent);
        Logger.LogDebug("Handling {LambdaType} event with payload {Payload}", LambdaType, serializedPayload);

        var payload = GetEventPayload(lambdaEvent);
        payload.Validate();

        await ProcessMessageAsync(payload);

        Logger.LogDebug("Lambda processed successfully");
    }

    public TPayload GetEventPayload(JsonElement lambdaEvent)
    {
        return JsonSerializer.Deserialize<TPayload>(lambdaEvent.GetRawText(), _jsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize JsonElement into {typeof(TPayload).Name}: {lambdaEvent}");
    }
}
