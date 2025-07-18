using System.ComponentModel.DataAnnotations;
using EasierLambda.Lib.Features.Payloads;

namespace EasierLambda.ExampleConsoleApp.Payloads;

public class CustomPayloadExample : LambdaPayloadBase
{
    [Required]
    public required string Name { get; set; }

    public string? Message { get; set; }
}
