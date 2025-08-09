using Amazon.Lambda.Core;
using EasierLambda.Lib.Features.Pipelines;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

await LambdaPipelineRunner.Run(args);
