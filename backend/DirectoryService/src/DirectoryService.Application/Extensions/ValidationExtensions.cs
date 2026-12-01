using FluentValidation.Results;
using Shared;
namespace DirectoryService.Application;
public static class ValidationExtensions
{
    public static Errors ToErrorr(this ValidationResult validationResult)
        => validationResult.Errors
            .Select(e => Errorr.Validation(e.ErrorCode, e.ErrorMessage, e.PropertyName))
            .ToArray();
    
}