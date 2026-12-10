namespace DirectoryService.Application;
using DirectoryService.Domain;
using FluentValidation;
using DirectoryService.Contracts;
using Shared;
using CSharpFunctionalExtensions;

public class UpdateLocationUseCase
{
    private readonly ILocationRepository _locationRepository;
    private readonly IValidator<UpdateLocationDto> _validator;

    public UpdateLocationUseCase(ILocationRepository locationRepository, IValidator<UpdateLocationDto> validator)
    {
        _locationRepository = locationRepository;
        _validator = validator;
    }

    public async Task<Result<Guid, Errors>> Handle(Guid id, UpdateLocationDto dto, CancellationToken ct)
    {
         var validationResult = await _validator.ValidateAsync(dto, ct);
        if (!validationResult.IsValid)
            return validationResult.ToErrorr();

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