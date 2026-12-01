namespace DirectoryService.Application;
using DirectoryService.Domain;
using Shared;
using CSharpFunctionalExtensions;
public interface IDepartmentRepository
{
    Task<Result<Department, Errors>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<bool, Errors>> AllLocationsExistAsync(IReadOnlyCollection<Guid> locationIds, CancellationToken ct = default);
    Task<Result<bool, Errors>> ExistsBySlugExceptIdAsync(string slug, Guid excludeId, CancellationToken ct = default);
    Task<UnitResult<Errors>> SaveAsync(Department department, IReadOnlyCollection<DepartmentLocation> links, CancellationToken ct = default);
    Task<Result<Guid, Errors>> UpdateAsync(Department department, CancellationToken ct = default);
}