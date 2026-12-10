namespace DirectoryService.Application;

using DirectoryService.Domain;
using Shared;
using FluentValidation;
using DirectoryService.Contracts;

public class CreateDepartmentValidator : AbstractValidator<CreateDepartmentDto>
{
    public CreateDepartmentValidator()
    {
        RuleFor(x => x.Name)
    .MustBeValueObject(DepartmentName.Create);

        RuleFor(x => x.Slug)
            .MustBeValueObject(DepartmentSlug.Create);

    }
}