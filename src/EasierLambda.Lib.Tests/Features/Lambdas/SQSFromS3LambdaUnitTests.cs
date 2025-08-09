using Amazon.Lambda.S3Events;
using Amazon.Lambda.SQSEvents;
using EasierLambda.Lib.Features.AWSServices;
using Microsoft.Extensions.Logging;
using static Amazon.Lambda.S3Events.S3Event;

namespace EasierLambda.Lib.Tests.Features.Lambdas;

public class SQSFromS3LambdaUnitTests
{
    private TestSQSFromS3Lambda _lambda = null!;
    private IS3Service _mockS3Service = null!;
    private SQSEvent _validSQSEvent = null!;
    private SQSEvent _invalidSQSEvent = null!;
    private SQSEvent _mixedSQSEvent = null!;
    private SQSEvent _multiS3RecordMixedValidityEvent = null!;

    public SQSFromS3LambdaUnitTests()
    {
        _mockS3Service = Substitute.For<IS3Service>();
        var logger = Substitute.For<ILogger>();
        _lambda = new TestSQSFromS3Lambda
        {
            S3Service = _mockS3Service,
            Logger = logger,
        };

        _mockS3Service.GetFileContentsAsync("test-bucket", "42").Returns("42");
        _mockS3Service.GetFileContentsAsync("test-bucket", "0").Returns("0");

        _validSQSEvent = new SQSEvent
        {
            Records =
            [
                new SQSEvent.SQSMessage
                {
                    MessageId = "1",
                    Body = JsonSerializer.Serialize(new S3Event
                    {
                        Records = new List<S3EventNotificationRecord>
                        {
                            new S3EventNotificationRecord
                            {
                                S3 = new S3Entity
                                {
                                    Bucket = new S3BucketEntity { Name = "test-bucket" },
                                    Object = new S3ObjectEntity { Key = "42" }
                                }
                            }
                        }
                    })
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
                    Body = JsonSerializer.Serialize(new S3Event
                    {
                        Records = new List<S3EventNotificationRecord>
                        {
                            new S3EventNotificationRecord
                            {
                                S3 = new S3Entity
                                {
                                    Bucket = new S3BucketEntity { Name = "test-bucket" },
                                    Object = new S3ObjectEntity { Key = "0" }
                                }
                            }
                        }
                    })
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
                    Body = JsonSerializer.Serialize(new S3Event
                    {
                        Records = new List<S3EventNotificationRecord>
                        {
                            new S3EventNotificationRecord
                            {
                                S3 = new S3Entity
                                {
                                    Bucket = new S3BucketEntity { Name = "test-bucket" },
                                    Object = new S3ObjectEntity { Key = "0" }
                                }
                            }
                        }
                    })
                },
                new SQSEvent.SQSMessage
                {
                    MessageId = "2",
                    Body = JsonSerializer.Serialize(new S3Event
                    {
                        Records = new List<S3EventNotificationRecord>
                        {
                            new S3EventNotificationRecord
                            {
                                S3 = new S3Entity
                                {
                                    Bucket = new S3BucketEntity { Name = "test-bucket" },
                                    Object = new S3ObjectEntity { Key = "42" }
                                }
                            }
                        }
                    })
                }
            ]
        };

        _multiS3RecordMixedValidityEvent = new SQSEvent
        {
            Records = new List<SQSEvent.SQSMessage>
            {
                new SQSEvent.SQSMessage
                {
                    MessageId = "1",
                    Body = JsonSerializer.Serialize(new S3Event
                    {
                        Records = new List<S3EventNotificationRecord>
                        {
                            new S3EventNotificationRecord
                            {
                                S3 = new S3Entity
                                {
                                    Bucket = new S3BucketEntity { Name = "test-bucket" },
                                    Object = new S3ObjectEntity { Key = "42" } // Valid record
                                }
                            },
                            new S3EventNotificationRecord
                            {
                                S3 = new S3Entity
                                {
                                    Bucket = new S3BucketEntity { Name = "test-bucket" },
                                    Object = new S3ObjectEntity { Key = "0" } // Invalid record
                                }
                            }
                        }
                    })
                }
            }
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
    public async Task Process_S3EventWithMultipleRecords_FailsEntireMessageOnSecondRecordFailure()
    {
        var response = await _lambda.HandleSQSLambdaEventAsync(_multiS3RecordMixedValidityEvent);

        response.BatchItemFailures.Count.ShouldBe(1);
        response.BatchItemFailures[0].ItemIdentifier.ShouldBe("1");
    }
}
