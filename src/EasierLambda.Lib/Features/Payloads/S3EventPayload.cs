namespace EasierLambda.Lib.Features.Payloads;

public class S3EventPayload<TPayload>
{
    public required string BucketName { get; set; }

    public required string ObjectKey { get; set; }

    public required TPayload Payload { get; set; }
}
