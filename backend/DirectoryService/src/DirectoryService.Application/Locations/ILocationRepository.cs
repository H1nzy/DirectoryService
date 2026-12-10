using DirectoryService.Domain;
using Shared;
using CSharpFunctionalExtensions;
namespace DirectoryService.Application;
public interface ILocationRepository
{
    Task<Result<Location, Errors>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<Guid, Errors>> AddAsync(Location location, CancellationToken ct = default);
    Task<Result<bool, Errors>> CheckName(LocationName name, CancellationToken ct = default);
    Task<Result<bool, Errors>> ExistsByNameExceptIdAsync(LocationName name, Guid excludeId, CancellationToken ct = default);
    Task<Result<Guid, Errors>> UpdateAsync(Location location, CancellationToken ct = default);

}