using CSharpFunctionalExtensions;
using DirectoryService.Contracts;
using DirectoryService.Domain;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Shared;

namespace DirectoryService.Application;

public class CreateLocationUseCase
{
    private readonly ILocationRepository _locationRepository;
    private readonly IValidator<CreateLocationDto> _validator;
    private readonly ILogger<CreateLocationUseCase> _logger;

    public CreateLocationUseCase(
        ILocationRepository locationRepository,
        IValidator<CreateLocationDto> validator,
        ILogger<CreateLocationUseCase> logger)
    {
        _locationRepository = locationRepository;
        _validator = validator;
        _logger = logger;
    }

    public async Task<Result<Guid, Errors>> Create(CreateLocationDto createLocationDto, CancellationToken ct = default)
    {
        var validationResult = await _validator.ValidateAsync(createLocationDto, ct);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning(
                "Location creation validation failed. Name: {LocationName}, ErrorsCount: {ErrorCount}",
                createLocationDto.Name,
                validationResult.Errors.Count);
            return validationResult.ToErrorr();
        }

        var nameResult = LocationName.Create(createLocationDto.Name);
        if (nameResult.IsFailure)
        {
            _logger.LogWarning(
                "Location name creation failed. Name: {LocationName}, Errors: {@Errors}",
                createLocationDto.Name,
                nameResult.Error);
            return nameResult.Error;
        }

        if (createLocationDto.Address is null)
        {
            _logger.LogWarning(
                "Location address is null. Name: {LocationName}",
                createLocationDto.Name);
            return Errorr.Validation(
                "location.address.is.null",
                "Адрес не может быть пустым",
                nameof(CreateLocationDto.Address)).ToErrors();
        }

        var addressResult = Address.Create(
            createLocationDto.Address.City,
            createLocationDto.Address.Street,
            createLocationDto.Address.House,
            createLocationDto.Address.Apartment);
        if (addressResult.IsFailure)
        {
            _logger.LogWarning(
                "Address creation failed. City: {City}, Street: {Street}, Errors: {@Errors}",
                createLocationDto.Address.City,
                createLocationDto.Address.Street,
                addressResult.Error);
            return addressResult.Error;
        }

        var isNameOccupiedResult = await _locationRepository.CheckName(nameResult.Value, ct);
        if (isNameOccupiedResult.IsFailure)
            return isNameOccupiedResult.Error;

        if (isNameOccupiedResult.Value)
        {
            _logger.LogWarning(
                "Location creation conflict: name already occupied. Name: {LocationName}",
                nameResult.Value.Value);
            return LocationErrorr.Locations.LocationConflictRequestException(nameResult.Value.Value);
        }

        var locationResult = Location.Create(nameResult.Value, addressResult.Value);
        if (locationResult.IsFailure)
        {
            _logger.LogWarning(
                "Location entity creation failed. Name: {LocationName}, Errors: {@Errors}",
                nameResult.Value.Value,
                locationResult.Error);
            return locationResult.Error;
        }

        var addResult = await _locationRepository.AddAsync(locationResult.Value, ct);
        if (addResult.IsFailure)
            return addResult.Error;

        _logger.LogInformation(
            "Location created. LocationId: {LocationId}, Name: {LocationName}, City: {City}",
            addResult.Value,
            nameResult.Value.Value,
            addressResult.Value.City);

        return addResult.Value;
    }
}
