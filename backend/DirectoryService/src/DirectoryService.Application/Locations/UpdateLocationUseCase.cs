using CSharpFunctionalExtensions;
using DirectoryService.Contracts;
using DirectoryService.Domain;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Shared;

namespace DirectoryService.Application;

public class UpdateLocationUseCase
{
    private readonly ILocationRepository _locationRepository;
    private readonly IValidator<UpdateLocationDto> _validator;
    private readonly ILogger<UpdateLocationUseCase> _logger;

    public UpdateLocationUseCase(
        ILocationRepository locationRepository,
        IValidator<UpdateLocationDto> validator,
        ILogger<UpdateLocationUseCase> logger)
    {
        _locationRepository = locationRepository;
        _validator = validator;
        _logger = logger;
    }

    public async Task<Result<Guid, Errors>> Handle(Guid id, UpdateLocationDto dto, CancellationToken ct)
    {
        var validationResult = await _validator.ValidateAsync(dto, ct);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning(
                "Location update validation failed. LocationId: {LocationId}, ErrorsCount: {ErrorCount}",
                id,
                validationResult.Errors.Count);
            return validationResult.ToErrorr();
        }

        var nameResult = LocationName.Create(dto.Name);
        if (nameResult.IsFailure)
            return nameResult.Error;

        if (dto.Address is null)
            return Errorr.Validation(
                "location.address.is.null",
                "Адрес не может быть пустым",
                nameof(UpdateLocationDto.Address)).ToErrors();

        var addressResult = Address.Create(
            dto.Address.City,
            dto.Address.Street,
            dto.Address.House,
            dto.Address.Apartment);
        if (addressResult.IsFailure)
            return addressResult.Error;

        var locationResult = await _locationRepository.GetByIdAsync(id, ct);
        if (locationResult.IsFailure)
        {
            if (locationResult.Error.Any(e => e.Type == ErrorType.NOTFOUND))
            {
                _logger.LogWarning("Location not found for update. LocationId: {LocationId}", id);
            }

            return locationResult.Error;
        }

        var isNameOccupied = await _locationRepository.ExistsByNameExceptIdAsync(nameResult.Value, id, ct);
        if (isNameOccupied.IsFailure)
            return isNameOccupied.Error;

        if (isNameOccupied.Value)
        {
            _logger.LogWarning(
                "Location update conflict: name already occupied. LocationId: {LocationId}, Name: {LocationName}",
                id,
                nameResult.Value.Value);
            return LocationErrorr.Locations.LocationConflictRequestException(nameResult.Value.Value);
        }

        var oldName = locationResult.Value.Name.Value;

        var updateResult = locationResult.Value.Update(nameResult.Value, addressResult.Value);
        if (updateResult.IsFailure)
            return updateResult.Error;

        var saveResult = await _locationRepository.UpdateAsync(locationResult.Value, ct);
        if (saveResult.IsFailure)
            return saveResult.Error;

        _logger.LogInformation(
            "Location updated. LocationId: {LocationId}, OldName: {OldName}, NewName: {NewName}",
            locationResult.Value.Id,
            oldName,
            nameResult.Value.Value);

        return locationResult.Value.Id;
    }
}
