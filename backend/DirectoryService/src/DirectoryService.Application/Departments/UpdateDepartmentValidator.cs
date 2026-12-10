namespace DirectoryService.Application;
using DirectoryService.Domain;
using Shared;
using FluentValidation;
using DirectoryService.Contracts;

public class UpdateDepartmentValidator : AbstractValidator<UpdateDepartmentDto>
{
    public UpdateDepartmentValidator()
    {
        RuleFor(x => x.Name)
    .MustBeValueObject(DepartmentName.Create);

RuleFor(x => x.Slug)
    .MustBeValueObject(DepartmentSlug.Create);

    }
}