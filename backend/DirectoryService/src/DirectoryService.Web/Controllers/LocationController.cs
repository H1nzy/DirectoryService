using DirectoryService.Contracts;
using Microsoft.AspNetCore.Mvc;
using Shared;
using CSharpFunctionalExtensions;
using DirectoryService.Application;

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
        return result.ToCreatedResponse(); // Вернет 201 Created + Envelope<Guid> или ошибку в Envelope
    }

    [HttpGet("{id:guid}")]
     public EndPointResult<object> Get(Guid id)
    {
        var result = Result.Failure<object, Errors>(
            Errorr.NotFound("location.not.found", $"Location with id {id} not found").ToErrors());
        return result; // 404 Not Found + Envelope с ошибкой
    }
    
    [HttpGet]
    public EndPointResult<object[]> GetAll()
    {
        var result = Result.Success<object[], Errors>(Array.Empty<object>());
        return result.ToOkResponse(); // 200 OK + Envelope
    }

    [HttpPatch("{id:guid}")]
    public async Task<EndPointResult<Guid>> Update([FromRoute] Guid id, [FromBody]UpdateLocationDto updateLocationDto, CancellationToken ct)
    {
        var result = await _updateLocationUseCase.Handle(id, updateLocationDto, ct);
        return result.ToOkResponse();
    }

    [HttpDelete("{id:guid}")]
     public EndPointResult Delete(Guid id)
    {
        var result = UnitResult.Success<Errors>();
        return result.ToOkResponse(); // 200 OK + пустой Envelope
    }
}