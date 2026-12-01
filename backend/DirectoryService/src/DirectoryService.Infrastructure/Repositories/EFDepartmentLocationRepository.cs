using DirectoryService.Application;
using DirectoryService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared;
using CSharpFunctionalExtensions;

namespace DirectoryService.Infrastructure;

public class EFDepartmentLocationRepository : IDepartmentLocationRepository
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<EFDepartmentLocationRepository> _logger;

    public EFDepartmentLocationRepository(AppDbContext appDbContext, ILogger<EFDepartmentLocationRepository> logger)
    {
        _dbContext = appDbContext;
        _logger = logger;
    }

    public async Task<Result<bool, Errors>> ExistsAsync(Guid departmentId, Guid locationId, CancellationToken ct = default)
    {
        try
        {
            var exists = await _dbContext.DepartmentLocations
                .AnyAsync(x => x.DepartmentId == departmentId && x.LocationId == locationId, ct);
            return Result.Success<bool, Errors>(exists);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка проверки связи {DepartmentId}/{LocationId}", departmentId, locationId);
            return Errorr.Errors(null, "Не удалось проверить связь").ToErrors();
        }
    }

    public async Task<Result<Guid, Errors>> AddAsync(DepartmentLocation link, CancellationToken ct = default)
    {
        try
        {
            await _dbContext.DepartmentLocations.AddAsync(link, ct);
            await _dbContext.SaveChangesAsync(ct);
            return Result.Success<Guid, Errors>(link.Id);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при сохранении связи подразделения с локацией {DepartmentLocationId}", link.Id);
            return Errorr.Errors(null, "Не удалось сохранить связь подразделения с локацией").ToErrors();
        }
    }

    public async Task<Result<bool, Errors>> DeleteAsync(Guid departmentId, Guid locationId, CancellationToken ct = default)
    {
        try
        {
            var deleted = await _dbContext.DepartmentLocations
                .Where(x => x.DepartmentId == departmentId && x.LocationId == locationId)
                .ExecuteDeleteAsync(ct);

            return Result.Success<bool, Errors>(deleted > 0);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка удаления связи {DepartmentId}/{LocationId}", departmentId, locationId);
            return Errorr.Errors(null, "Не удалось удалить связь").ToErrors();
        }
    }
}