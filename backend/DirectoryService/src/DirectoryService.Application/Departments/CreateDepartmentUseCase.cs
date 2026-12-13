using CSharpFunctionalExtensions;
using DirectoryService.Contracts;
using DirectoryService.Domain;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Shared;

namespace DirectoryService.Application;

public class CreateDepartmentUseCase
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IValidator<CreateDepartmentDto> _departmentValidator;
    private readonly ILogger<CreateDepartmentUseCase> _logger;

    public CreateDepartmentUseCase(
        IDepartmentRepository departmentRepository,
        IValidator<CreateDepartmentDto> departmentValidator,
        ILogger<CreateDepartmentUseCase> logger)
    {
        _departmentRepository = departmentRepository;
        _departmentValidator = departmentValidator;
        _logger = logger;
    }

    public async Task<Result<Department, Errors>> CreateAsync(CreateDepartmentDto createDepartmentDto, CancellationToken ct = default)
    {
        var validator = await _departmentValidator.ValidateAsync(createDepartmentDto, ct);
        if (!validator.IsValid)
        {
            _logger.LogWarning(
                "Department creation validation failed. Name: {DepartmentName}, Slug: {Slug}, ErrorsCount: {ErrorCount}",
                createDepartmentDto.Name,
                createDepartmentDto.Slug,
                validator.Errors.Count);
            return validator.ToErrorr();
        }

        var nameResult = DepartmentName.Create(createDepartmentDto.Name);
        if (nameResult.IsFailure)
            return nameResult.Error;

        var slugResult = DepartmentSlug.Create(createDepartmentDto.Slug);
        if (slugResult.IsFailure)
            return slugResult.Error;

        string? parentPath = null;

        if (createDepartmentDto.ParentId.HasValue)
        {
            var parentDepartmentResult = await _departmentRepository.GetByIdAsync(createDepartmentDto.ParentId.Value, ct);
            if (parentDepartmentResult.IsFailure)
            {
                if (parentDepartmentResult.Error.Any(e => e.Type == ErrorType.NOTFOUND))
                {
                    _logger.LogWarning(
                        "Parent department not found. ParentDepartmentId: {ParentDepartmentId}, Name: {DepartmentName}",
                        createDepartmentDto.ParentId.Value,
                        createDepartmentDto.Name);
                }

                return parentDepartmentResult.Error;
            }

            parentPath = parentDepartmentResult.Value.Path;
        }

        if (createDepartmentDto.LocationIds is { Count: > 0 })
        {
            var locationsExistResult = await _departmentRepository.AllLocationsExistAsync(createDepartmentDto.LocationIds, ct);
            if (locationsExistResult.IsFailure)
                return locationsExistResult.Error;

            if (!locationsExistResult.Value)
            {
                _logger.LogWarning(
                    "Some locations not found for new department. Name: {DepartmentName}, LocationIds: {@LocationIds}",
                    createDepartmentDto.Name,
                    createDepartmentDto.LocationIds);
                return DepartmentErrorr.Departments.DepartmentLocationsNotFoundRequestException(createDepartmentDto.LocationIds);
            }
        }

        var departmentResult = Department.Create(
            nameResult.Value,
            slugResult.Value,
            createDepartmentDto.ParentId,
            parentPath);

        if (departmentResult.IsFailure)
            return departmentResult.Error;

        var newDepartment = departmentResult.Value;

        var links = new List<DepartmentLocation>();
        if (createDepartmentDto.LocationIds is { Count: > 0 })
        {
            foreach (var locationId in createDepartmentDto.LocationIds)
            {
                var linkResult = DepartmentLocation.Create(newDepartment.Id, locationId, false);
                if (linkResult.IsFailure)
                    return linkResult.Error;

                links.Add(linkResult.Value);
            }
        }

        var saveResult = await _departmentRepository.SaveAsync(newDepartment, links, ct);
        if (saveResult.IsFailure)
            return saveResult.Error;

        _logger.LogInformation(
            "Department created. DepartmentId: {DepartmentId}, Name: {DepartmentName}, Slug: {Slug}, ParentId: {ParentId}, LocationsCount: {LocationsCount}",
            newDepartment.Id,
            newDepartment.Name.Value,
            newDepartment.Slug.Value,
            newDepartment.ParentId,
            links.Count);

        return newDepartment;
    }
}
