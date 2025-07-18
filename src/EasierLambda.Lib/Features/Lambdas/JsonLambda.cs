using EasierLambda.Lib.Features.Payloads;
using Microsoft.Extensions.Logging;

namespace EasierLambda.Lib.Features.Lambdas;

public abstract class JsonLambda<TPayload> : LambdaBase<TPayload>
    where TPayload : LambdaPayloadBase
{
    protected static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public override LambdaType LambdaType => LambdaType.Json;

    // Lambda Function entry point
    public async Task HandleJsonLambdaEventAsync(JsonElement lambdaEvent)
    {
        var serializedPayload = JsonSerializer.Serialize(lambdaEvent, JsonOptions);
        Logger.LogDebug("Handling {LambdaType} event with payload {Payload}", LambdaType, serializedPayload);

        var payload = GetEventPayload(lambdaEvent);
        payload.Validate();

        await ProcessMessageAsync(payload);

        Logger.LogDebug("Lambda processed successfully");
    }

    public TPayload GetEventPayload(JsonElement lambdaEvent)
    {
        return JsonSerializer.Deserialize<TPayload>(lambdaEvent.GetRawText(), JsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize JsonElement into {typeof(TPayload).Name}: {lambdaEvent}");
    }
}
