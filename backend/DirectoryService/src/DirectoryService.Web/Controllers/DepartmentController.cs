using DirectoryService.Contracts;
using Microsoft.AspNetCore.Mvc;
using DirectoryService.Domain;
using CSharpFunctionalExtensions;
using Shared;
using DirectoryService.Application;

namespace DirectoryService.Web;

[ApiController]
[Route("departments")]

public class DepartmentController : ControllerBase
{
    private readonly CreateDepartmentUseCase _createDepartmentUseCase;
    private readonly UpdateDepartmentUseCase _updateDepartmentUseCase;
    
    public DepartmentController(CreateDepartmentUseCase createDepartmentUseCase, UpdateDepartmentUseCase updateDepartmentUseCase)
    {
        _createDepartmentUseCase = createDepartmentUseCase;
        _updateDepartmentUseCase = updateDepartmentUseCase;

    }
    [HttpPost]

    public async Task<EndPointResult<Department>> Create([FromBody] CreateDepartmentDto createDepartmentDto, CancellationToken ct)
    {
        var result = await _createDepartmentUseCase.CreateAsync(createDepartmentDto, ct);
        return result.ToCreatedResponse();
    }

    [HttpGet("{id:guid}")]
    public EndPointResult<object> Get(Guid id)
    {
        var result = Result.Failure<object, Errors>(
            Errorr.NotFound("department.not.found", $"Department with id {id} not found").ToErrors());
        return result; // Вернёт 404 Not Found + Envelope с ошибкой
    }

    [HttpGet]
   public EndPointResult<object[]> GetAll()
    {
        var result = Result.Success<object[], Errors>(Array.Empty<object>());
        return result.ToOkResponse(); // Вернёт 200 OK + Envelope
    }

    [HttpPatch("{id:guid}")]
    public async Task<EndPointResult<Guid>> Update([FromRoute] Guid id, [FromBody] UpdateDepartmentDto updateDepartmentDto, CancellationToken ct)
    {
        var result = await _updateDepartmentUseCase.Handle(id, updateDepartmentDto, ct);
        return result.ToOkResponse();
    }

    [HttpDelete("{id:guid}")]
    public EndPointResult Delete(Guid id)
    {
        var result = UnitResult.Success<Errors>();
        return result.ToOkResponse(); // Вернёт 200 OK + пустой Envelope
    }
    
}