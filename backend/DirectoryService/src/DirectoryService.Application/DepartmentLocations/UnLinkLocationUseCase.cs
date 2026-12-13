using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using Shared;

namespace DirectoryService.Application;

public class UnLinkLocationUseCase
{
    private readonly IDepartmentLocationRepository _deplocrep;
    private readonly ILogger<UnLinkLocationUseCase> _logger;

    public UnLinkLocationUseCase(
        IDepartmentLocationRepository deplocrep,
        ILogger<UnLinkLocationUseCase> logger)
    {
        _deplocrep = deplocrep;
        _logger = logger;
    }

    public async Task<UnitResult<Errors>> Delete(Guid departmentId, Guid locationId, CancellationToken ct = default)
    {
        var existsResult = await _deplocrep.ExistsAsync(departmentId, locationId, ct);
        if (existsResult.IsFailure)
            return existsResult.Error;

        if (!existsResult.Value)
        {
            _logger.LogWarning(
                "Link not found for unlinking. DepartmentId: {DepartmentId}, LocationId: {LocationId}",
                departmentId,
                locationId);
            return DepartmentLocationErrorr.LinkNotFoundRequestException(departmentId, locationId);
        }

        var deleteResult = await _deplocrep.DeleteAsync(departmentId, locationId, ct);
        if (deleteResult.IsFailure)
            return deleteResult.Error;

        _logger.LogInformation(
            "Location unlinked from department. DepartmentId: {DepartmentId}, LocationId: {LocationId}",
            departmentId,
            locationId);

        return UnitResult.Success<Errors>();
    }
}
