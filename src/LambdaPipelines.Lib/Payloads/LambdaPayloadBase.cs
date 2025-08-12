using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace OMSIntegration.Lib.Payloads;

public abstract class LambdaPayloadBase
{
    public virtual void Validate()
    {
        var validationContext = new ValidationContext(this);
        var validationResults = new List<ValidationResult>();

        if (!Validator.TryValidateObject(this, validationContext, validationResults, validateAllProperties: true))
        {
            var errors = string.Join(", ", validationResults.Select(r => r.ErrorMessage));
            throw new ValidationException($"Payload validation failed: {errors}");
        }
    }
}
