using System.ComponentModel.DataAnnotations;

namespace EasierLambda.Lib.Tests.Features.Payloads;

public class LambdaPayloadBaseUnitTests
{
    [Fact]
    public void Validate_ValidPayload_NoExceptionThrown()
    {
        var payload = new TestPayload { RequiredValue = 10, OptionalValue = "Optional" };
        Should.NotThrow(() => payload.Validate());
    }

    [Fact]
    public void Validate_InvalidRequiredValue_ThrowsValidationException()
    {
        var payload = new TestPayload { RequiredValue = 0, OptionalValue = "Optional" };
        var exception = Should.Throw<ValidationException>(() => payload.Validate());
        exception.Message.ShouldBe("Payload validation failed: RequiredValue must be greater than 0.");
    }

    [Fact]
    public void Validate_MissingRequiredValue_ThrowsValidationException()
    {
        var payload = new TestPayload { OptionalValue = "Optional" };
        var exception = Should.Throw<ValidationException>(() => payload.Validate());
        exception.Message.ShouldBe("Payload validation failed: RequiredValue is required.");
    }

    [Fact]
    public void Validate_NoOptionalValue_NoExceptionThrown()
    {
        var payload = new TestPayload { RequiredValue = 10 };
        Should.NotThrow(() => payload.Validate());
    }

    [Fact]
    public void Validate_ValidLongValue_NoExceptionThrown()
    {
        var payload = new TestLongPayload
        {
            LongValue = 23108741218
        };
        Should.NotThrow(() => payload.Validate());
    }

    [Fact]
    public void Validate_LongValueOutOfRange_ThrowsValidationException()
    {
        var payload = new TestLongPayload
        {
            LongValue = -1 // Invalid value
        };
        var exception = Should.Throw<ValidationException>(() => payload.Validate());
        exception.Message.ShouldBe("Payload validation failed: LongValue must be a positive long value.");
    }
}
