using Amazon.Lambda.SQSEvents;
using OMSIntegration.Lib.Payloads;

namespace OMSIntegration.Lib.Lambdas;

public abstract class SQSFromApiGatewayLambda<TPayload> : SQSLambda<TPayload>
    where TPayload : LambdaPayloadBase
{
    public override LambdaType LambdaType => LambdaType.SQSFromApiGateway;

    // There is no functional difference at this time between SQSLambda and SQSFromApiGatewayLambda
    // Creating this distinction in case the implementation diverges in the future
    // and also to be able to drive Localstack deployment conventions based on the LambdaType
}
