using CSharpFunctionalExtensions;
using DirectoryService.Contracts;
using DirectoryService.Domain;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Shared;

namespace DirectoryService.Application;

public class UpdateDepartmentUseCase
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IValidator<UpdateDepartmentDto> _validator;
    private readonly ILogger<UpdateDepartmentUseCase> _logger;

    public UpdateDepartmentUseCase(
        IDepartmentRepository departmentRepository,
        IValidator<UpdateDepartmentDto> validator,
        ILogger<UpdateDepartmentUseCase> logger)
    {
        _departmentRepository = departmentRepository;
        _validator = validator;
        _logger = logger;
    }

    public async Task<Result<Guid, Errors>> Handle(Guid id, UpdateDepartmentDto dto, CancellationToken ct)
    {
        var validator = await _validator.ValidateAsync(dto, ct);
        if (!validator.IsValid)
        {
            _logger.LogWarning(
                "Department update validation failed. DepartmentId: {DepartmentId}, ErrorsCount: {ErrorCount}",
                id,
                validator.Errors.Count);
            return validator.ToErrorr();
        }

        var slugResult = DepartmentSlug.Create(dto.Slug);
        if (slugResult.IsFailure)
            return slugResult.Error;

        var nameResult = DepartmentName.Create(dto.Name);
        if (nameResult.IsFailure)
            return nameResult.Error;

        var departmentResult = await _departmentRepository.GetByIdAsync(id, ct);
        if (departmentResult.IsFailure)
        {
            if (departmentResult.Error.Any(e => e.Type == ErrorType.NOTFOUND))
            {
                _logger.LogWarning("Department not found for update. DepartmentId: {DepartmentId}", id);
            }

            return departmentResult.Error;
        }

        var isSlugOccupied = await _departmentRepository.ExistsBySlugExceptIdAsync(dto.Slug, id, ct);
        if (isSlugOccupied.IsFailure)
            return isSlugOccupied.Error;

        if (isSlugOccupied.Value)
        {
            _logger.LogWarning(
                "Department update conflict: slug already occupied. DepartmentId: {DepartmentId}, Slug: {Slug}",
                id,
                dto.Slug);
            return DepartmentErrorr.Departments.DepartmentSlugConflictRequestException(dto.Slug, id);
        }

        var oldName = departmentResult.Value.Name.Value;
        var oldSlug = departmentResult.Value.Slug.Value;

        var updateResult = departmentResult.Value.Update(nameResult.Value, slugResult.Value);
        if (updateResult.IsFailure)
            return updateResult.Error;

        var saveResult = await _departmentRepository.UpdateAsync(departmentResult.Value, ct);
        if (saveResult.IsFailure)
            return saveResult.Error;

        _logger.LogInformation(
            "Department updated. DepartmentId: {DepartmentId}, OldName: {OldName}, NewName: {NewName}, OldSlug: {OldSlug}, NewSlug: {NewSlug}",
            departmentResult.Value.Id,
            oldName,
            nameResult.Value.Value,
            oldSlug,
            slugResult.Value.Value);

        return departmentResult.Value.Id;
    }
}
