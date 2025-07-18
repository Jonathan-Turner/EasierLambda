using System.ComponentModel.DataAnnotations;
using EasierLambda.Lib.Features.Payloads;
using RangeAttribute = System.ComponentModel.DataAnnotations.RangeAttribute;

namespace EasierLambda.Lib.Tests.Features.Payloads;

public class TestPayload : LambdaPayloadBase
{
    [Required(ErrorMessage = "RequiredValue is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "RequiredValue must be greater than 0.")]
    public int? RequiredValue { get; set; }

    public string? OptionalValue { get; set; }
}

public class TestLongPayload : LambdaPayloadBase
{
    [Required(ErrorMessage = "LongValue is required.")]
    [Range(typeof(long), "1", "9223372036854775807", ErrorMessage = "LongValue must be a positive long value.")]
    public long LongValue { get; set; }
}
