using CSharpFunctionalExtensions;
using DirectoryService.Application;
using DirectoryService.Contracts;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace DirectoryService.Web;

[ApiController]
[Route("locations")]
public class LocationController : ControllerBase
{
    private readonly CreateLocationUseCase _createLocationUseCase;
    private readonly UpdateLocationUseCase _updateLocationUseCase;

    public LocationController(CreateLocationUseCase createLocationUseCase, UpdateLocationUseCase updateLocationUseCase)
    {
        _createLocationUseCase = createLocationUseCase;
        _updateLocationUseCase = updateLocationUseCase;
    }

    [HttpPost]
    public async Task<EndPointResult<Guid>> Create(
        [FromBody] CreateLocationDto createLocationDto,
        CancellationToken ct)
    {
        var result = await _createLocationUseCase.Create(createLocationDto, ct);
        return result.ToCreatedResponse();
    }

    [HttpGet("{id:guid}")]
    public EndPointResult<object> Get(Guid id)
    {
        var result = Result.Failure<object, Errors>(
            Errorr.NotFound("location.not.found", $"Location with id {id} not found").ToErrors());
        return result;
    }

    [HttpGet]
    public async Task<EndPointResult<object[]>> GetAll(
        [FromQuery] GetLocationsQuery query,
        [FromServices] IValidator<GetLocationsQuery> validator,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(query, ct);
        if (!validationResult.IsValid)
            return Result.Failure<object[], Errors>(validationResult.ToErrorr()).ToOkResponse();

        var result = Result.Success<object[], Errors>(Array.Empty<object>());
        return result.ToOkResponse();
    }

    [HttpPatch("{id:guid}")]
    public async Task<EndPointResult<Guid>> Update([FromRoute] Guid id, [FromBody] UpdateLocationDto updateLocationDto, CancellationToken ct)
    {
        var result = await _updateLocationUseCase.Handle(id, updateLocationDto, ct);
        return result.ToOkResponse();
    }

    [HttpDelete("{id:guid}")]
    public EndPointResult Delete(Guid id)
    {
        var result = UnitResult.Success<Errors>();
        return result.ToOkResponse();
    }
}
