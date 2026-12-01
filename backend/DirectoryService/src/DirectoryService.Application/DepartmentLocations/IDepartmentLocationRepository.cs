namespace DirectoryService.Application;
using DirectoryService.Domain;
using Shared;
using CSharpFunctionalExtensions;
public interface IDepartmentLocationRepository
{
    Task<Result<bool, Errors>> ExistsAsync(Guid departmentId, Guid locationId, CancellationToken ct = default);
    Task<Result<Guid, Errors>> AddAsync(DepartmentLocation link, CancellationToken ct = default);
    Task<Result<bool, Errors>> DeleteAsync(Guid departmentId, Guid locationId, CancellationToken ct = default);
}