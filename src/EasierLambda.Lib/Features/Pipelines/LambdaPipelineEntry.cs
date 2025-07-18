namespace EasierLambda.Lib.Features.Pipelines;

public class LambdaPipelineEntry
{
    public required string LambdaType { get; set; }

    public required JsonElement Payload { get; set; }
}
