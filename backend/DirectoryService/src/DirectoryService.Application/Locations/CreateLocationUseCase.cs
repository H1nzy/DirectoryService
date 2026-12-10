using DirectoryService.Contracts;
using FluentValidation;
using Shared;
using CSharpFunctionalExtensions;
using DirectoryService.Domain;

namespace DirectoryService.Application;

public class CreateLocationUseCase
{
    private readonly ILocationRepository _locationRepository;
    private readonly IValidator<CreateLocationDto> _validator;

    public CreateLocationUseCase(ILocationRepository locationRepository, IValidator<CreateLocationDto> validator)
    {
        _locationRepository = locationRepository;
        _validator = validator;
    }

    public async Task<Result<Guid, Errors>> Create(CreateLocationDto createLocationDto, CancellationToken ct = default)
    {
        var validationResult = await _validator.ValidateAsync(createLocationDto, ct);
        if (!validationResult.IsValid)
            return validationResult.ToErrorr();

        var nameResult = LocationName.Create(createLocationDto.Name);
        if (nameResult.IsFailure)
            return nameResult.Error;

        if (createLocationDto.Address is null)
            return Errorr.Validation(
                "location.address.is.null",
                "Адрес не может быть пустым",
                nameof(CreateLocationDto.Address)).ToErrors();

        var addressResult = Address.Create(
            createLocationDto.Address.City,
            createLocationDto.Address.Street,
            createLocationDto.Address.House,
            createLocationDto.Address.Apartment);
        if (addressResult.IsFailure)
            return addressResult.Error;

        var isNameOccupiedResult = await _locationRepository.CheckName(nameResult.Value, ct);
        if (isNameOccupiedResult.IsFailure)
            return isNameOccupiedResult.Error;

        if (isNameOccupiedResult.Value)
            return LocationErrorr.Locations.LocationConflictRequestException(nameResult.Value.Value);

        var locationResult = Location.Create(nameResult.Value, addressResult.Value);
        if (locationResult.IsFailure)
            return locationResult.Error;

        var addResult = await _locationRepository.AddAsync(locationResult.Value, ct);
        if (addResult.IsFailure)
            return addResult.Error;

        return addResult.Value;
    }
}