using DirectoryService.Contracts;
using FluentValidation;
using Shared;

namespace DirectoryService.Application;

public class GetLocationsQueryValidator : AbstractValidator<GetLocationsQuery>
{
    public GetLocationsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithError(Errorr.Validation(
                "query.page.invalid",
                "Номер страницы должен быть больше 0",
                nameof(GetLocationsQuery.Page)));

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithError(Errorr.Validation(
                "query.page_size.invalid",
                "Размер страницы должен быть от 1 до 100",
                nameof(GetLocationsQuery.PageSize)));
    }
}
