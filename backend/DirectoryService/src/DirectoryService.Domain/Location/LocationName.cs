using System.Text.RegularExpressions;
using CSharpFunctionalExtensions;
using Shared;

namespace DirectoryService.Domain;

public sealed partial record LocationName
{
    public const int MinLength = 2;
    public const int MaxLength = 100;

    public string Value { get; }

    private LocationName(string value)
    {
        Value = value;
    }

    public static Result<LocationName, Errors> Create(string? value)
    {
        List<Errorr> errors = [];

        if (string.IsNullOrWhiteSpace(value))
            errors.Add(Errorr.Validation(
                "location.name.is.empty",
                "Name не может быть пустым"));
        else
        {
            var normalized = value.Trim();

            if (normalized.Length < MinLength || normalized.Length > MaxLength)
                errors.Add(Errorr.Validation(
                   "location.name.length.is.invalid",
                   $"Name должен быть от {MinLength} до {MaxLength} символов"));
        }

        if (errors.Count > 0)
            return new Errors(errors);

        return Result.Success<LocationName, Errors>(new LocationName(value!.Trim()));
    }
}