using EasierLambda.Lib.Features.Lambdas;

namespace EasierLambda.Lib.Features.Pipelines;

public class LambdaPipeline
{
    public required string Name { get; set; }

    public required List<LambdaPipelineEntry> Entries { get; set; } = [];
}
