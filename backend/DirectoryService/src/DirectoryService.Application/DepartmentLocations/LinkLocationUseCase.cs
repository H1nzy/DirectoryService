using CSharpFunctionalExtensions;
using DirectoryService.Domain;
using Microsoft.Extensions.Logging;
using Shared;

namespace DirectoryService.Application;

public class LinkLocationUseCase
{
    private readonly IDepartmentLocationRepository _deplocrep;
    private readonly IDepartmentRepository _deprep;
    private readonly ILocationRepository _locrep;
    private readonly ILogger<LinkLocationUseCase> _logger;

    public LinkLocationUseCase(
        IDepartmentLocationRepository deplocrep,
        IDepartmentRepository deprep,
        ILocationRepository locrep,
        ILogger<LinkLocationUseCase> logger)
    {
        _deplocrep = deplocrep;
        _deprep = deprep;
        _locrep = locrep;
        _logger = logger;
    }

    public async Task<Result<Guid, Errors>> Create(Guid departmentId, Guid locationId, CancellationToken ct = default)
    {
        var departmentResult = await _deprep.GetByIdAsync(departmentId, ct);
        if (departmentResult.IsFailure)
        {
            if (departmentResult.Error.Any(e => e.Type == ErrorType.NOTFOUND))
            {
                _logger.LogWarning(
                    "Department not found when linking location. DepartmentId: {DepartmentId}, LocationId: {LocationId}",
                    departmentId,
                    locationId);
            }

            return departmentResult.Error;
        }

        var locationResult = await _locrep.GetByIdAsync(locationId, ct);
        if (locationResult.IsFailure)
        {
            if (locationResult.Error.Any(e => e.Type == ErrorType.NOTFOUND))
            {
                _logger.LogWarning(
                    "Location not found when linking to department. DepartmentId: {DepartmentId}, LocationId: {LocationId}",
                    departmentId,
                    locationId);
            }

            return locationResult.Error;
        }

        var existsResult = await _deplocrep.ExistsAsync(departmentId, locationId, ct);
        if (existsResult.IsFailure)
            return existsResult.Error;

        if (existsResult.Value)
        {
            _logger.LogWarning(
                "Link between department and location already exists. DepartmentId: {DepartmentId}, LocationId: {LocationId}",
                departmentId,
                locationId);
            return DepartmentLocationErrorr.ExistsConflictRequestException(departmentId, locationId);
        }

        var linkResult = DepartmentLocation.Create(departmentId, locationId, false);
        if (linkResult.IsFailure)
        {
            _logger.LogWarning(
                "DepartmentLocation entity creation failed. DepartmentId: {DepartmentId}, LocationId: {LocationId}",
                departmentId,
                locationId);
            return linkResult.Error;
        }

        var addResult = await _deplocrep.AddAsync(linkResult.Value, ct);
        if (addResult.IsFailure)
            return addResult.Error;

        _logger.LogInformation(
            "Location linked to department. LinkId: {LinkId}, DepartmentId: {DepartmentId}, LocationId: {LocationId}",
            addResult.Value,
            departmentId,
            locationId);

        return addResult.Value;
    }
}
