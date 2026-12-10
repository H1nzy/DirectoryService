using FluentValidation;
using DirectoryService.Contracts;
using DirectoryService.Domain;
using Shared;
namespace DirectoryService.Application;

public class CreateLocationValidator : AbstractValidator<CreateLocationDto>
{
    public CreateLocationValidator()
    {
        RuleFor(x => x.Name)
            .MustBeValueObject(LocationName.Create);
        RuleFor(x => x.Address)
    .NotNull()
    .WithError(Errorr.Validation(
        "location.address.is.null",
        "Адрес не может быть пустым",
        nameof(CreateLocationDto.Address)));

RuleFor(x => x.Address)
    .MustBeValueObject(dto => Address.Create(dto.City, dto.Street, dto.House, dto.Apartment))
    .When(x => x.Address is not null);

    }
}