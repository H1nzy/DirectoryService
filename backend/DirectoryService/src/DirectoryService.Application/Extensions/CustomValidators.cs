using System.Text.Json;
using CSharpFunctionalExtensions;
using FluentValidation;
using Shared;

namespace DirectoryService.Application;

public static class CustomValidators
{
    public static IRuleBuilderOptionsConditions<T, TElement> MustBeValueObject<T, TElement, TValueObject>(
        this IRuleBuilder<T, TElement> ruleBuilder,
        Func<TElement, Result<TValueObject, Errors>> factoryMethod)
    {
        return ruleBuilder.Custom((value, context) =>
        {
            var result = factoryMethod(value);
            if (result.IsSuccess)
                return;

            foreach (var error in result.Error)
            {
                var field = string.IsNullOrWhiteSpace(error.InvalidField)
                ? context.PropertyPath
                : $"{context.PropertyPath}.{error.InvalidField}";

                var errorWithField = error.WithInvalidField(field);

                context.AddFailure(JsonSerializer.Serialize(errorWithField));
            }
        });
    }

    public static IRuleBuilderOptions<T, TProperty> WithError<T, TProperty>(
        this IRuleBuilderOptions<T, TProperty> rule,
        Errorr error)
    {
        return rule.WithMessage(JsonSerializer.Serialize(error)); // Верни rule.WithMessage(...) с сериализованным error
    }
}
