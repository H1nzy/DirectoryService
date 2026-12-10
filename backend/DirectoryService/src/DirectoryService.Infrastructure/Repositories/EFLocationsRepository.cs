using DirectoryService.Application;
using DirectoryService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared;
using CSharpFunctionalExtensions;

namespace DirectoryService.Infrastructure;

public class EFLocationsRepository : ILocationRepository
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<EFLocationsRepository> _logger;

    public EFLocationsRepository(AppDbContext appDbContext, ILogger<EFLocationsRepository> logger)
    {
        _dbContext = appDbContext;
        _logger = logger;
    }

    public async Task<Result<Guid, Errors>> AddAsync(Location location, CancellationToken ct = default)
    {
        try
        {
            await _dbContext.Locations.AddAsync(location, ct);
            await _dbContext.SaveChangesAsync(ct);
            return Result.Success<Guid, Errors>(location.Id);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при сохранении локации {LocationId} через EF Core", location.Id);
            return Errorr.Errors(null, "Не удалось сохранить локацию").ToErrors();
        }
    }

    public async Task<Result<Location, Errors>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var location = await _dbContext.Locations.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (location is null)
                return Errorr.NotFound(null, $"Локация {id} не найдена").ToErrors();
            return Result.Success<Location, Errors>(location);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка чтения локации {LocationId}", id);
            return Errorr.Errors(null, "Не удалось прочитать локацию").ToErrors();
        }
    }

    public async Task<Result<bool, Errors>> CheckName(LocationName name, CancellationToken ct = default)
    {
        try
        {
            var exists = await _dbContext.Locations.AnyAsync(x => x.Name == name, ct);
            return Result.Success<bool, Errors>(exists);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка проверки имени локации {Name}", name);
            return Errorr.Errors(null, "Не удалось проверить имя локации").ToErrors();
        }
    }

    public async Task<Result<bool, Errors>> ExistsByNameExceptIdAsync(LocationName name, Guid excludeId, CancellationToken ct = default)
    {
        try
        {
            var exists = await _dbContext.Locations.AnyAsync(x => x.Name == name && x.Id != excludeId, ct);
            return Result.Success<bool, Errors>(exists);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка проверки имени локации {Name} (excludeId={ExcludeId})", name, excludeId);
            return Errorr.Errors(null, "Не удалось проверить имя локации").ToErrors();
        }
    }

    public async Task<Result<Guid, Errors>> UpdateAsync(Location location, CancellationToken ct = default)
    {
        try
        {
            _dbContext.Locations.Update(location);
            await _dbContext.SaveChangesAsync(ct);
            return Result.Success<Guid, Errors>(location.Id);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обновления локации {LocationId} через EF Core", location.Id);
            return Errorr.Errors(null, "Не удалось обновить локацию").ToErrors();
        }
    }
}