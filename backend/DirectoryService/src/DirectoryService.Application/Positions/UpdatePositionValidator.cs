using DirectoryService.Contracts;
using DirectoryService.Domain;
using FluentValidation;

namespace DirectoryService.Application;

public class UpdatePositionValidator : AbstractValidator<UpdatePositionDto>
{
    public UpdatePositionValidator()
    {
        RuleFor(x => x.Name)
            .MustBeValueObject(PositionName.Create);
    }
}
