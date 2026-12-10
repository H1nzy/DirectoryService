using DirectoryService.Contracts;
using DirectoryService.Domain;
using FluentValidation;

namespace DirectoryService.Application;

public class CreatePositionValidator : AbstractValidator<CreatePositionDto>
{
    public CreatePositionValidator()
    {
        RuleFor(x => x.Name)
            .MustBeValueObject(PositionName.Create);
    }
}
