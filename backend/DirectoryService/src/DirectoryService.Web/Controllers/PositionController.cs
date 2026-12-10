using CSharpFunctionalExtensions;
using DirectoryService.Application;
using DirectoryService.Contracts;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace DirectoryService.Web;

[ApiController]
[Route("positions")]
public class PositionController : ControllerBase
{
    [HttpPost]
    public async Task<EndPointResult<Guid>> Create(
        [FromBody] CreatePositionDto createPositionDto,
        [FromServices] IValidator<CreatePositionDto> validator,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(createPositionDto, ct);
        if (!validationResult.IsValid)
            return Result.Failure<Guid, Errors>(validationResult.ToErrorr()).ToCreatedResponse();

        return Result.Success<Guid, Errors>(Guid.NewGuid()).ToCreatedResponse();
    }

    [HttpGet("{id:guid}")]
    public EndPointResult<object> Get(Guid id)
    {
        return Result.Failure<object, Errors>(
            Errorr.NotFound("position.not.found", $"Position with id {id} not found").ToErrors());
    }

    [HttpGet]
    public EndPointResult<object[]> GetAll()
    {
        return Result.Success<object[], Errors>(Array.Empty<object>()).ToOkResponse();
    }

    [HttpPut("{id:guid}")]
    public async Task<EndPointResult> Update(
        [FromRoute] Guid id,
        [FromBody] UpdatePositionDto updatePositionDto,
        [FromServices] IValidator<UpdatePositionDto> validator,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(updatePositionDto, ct);
        if (!validationResult.IsValid)
            return UnitResult.Failure(validationResult.ToErrorr()).ToOkResponse();

        return UnitResult.Success<Errors>().ToOkResponse();
    }

    [HttpDelete("{id:guid}")]
    public EndPointResult Delete(Guid id)
    {
        return UnitResult.Success<Errors>().ToOkResponse();
    }
}
