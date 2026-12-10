using System.Text.Json;
using FluentValidation.Results;
using Shared;

namespace DirectoryService.Application;

public static class ValidationExtensions
{
    public static Errors ToErrorr(this ValidationResult validationResult)
    {
        var errors = validationResult.Errors.Select(failure =>
        {
            try
            {
                var error = JsonSerializer.Deserialize<Errorr>(failure.ErrorMessage);
                if (error is not null)
                    return error;
            }
            catch (JsonException)
            {
                // no comments
            }

            return Errorr.Validation(
                failure.ErrorCode,
                failure.ErrorMessage,
                failure.PropertyName);
        });

        return new Errors(errors);
    }
}
