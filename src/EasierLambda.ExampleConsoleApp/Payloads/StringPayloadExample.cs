using System.ComponentModel.DataAnnotations;
using EasierLambda.Lib.Features.Payloads;

namespace EasierLambda.ExampleConsoleApp.Payloads;

public class StringPayloadExample : LambdaPayloadBase
{
    [Required]
    public required string Message { get; set; }
}
