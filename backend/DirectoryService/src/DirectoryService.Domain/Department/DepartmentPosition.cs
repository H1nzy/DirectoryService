using CSharpFunctionalExtensions;
using Shared;

namespace DirectoryService.Domain;

public class DepartmentPosition
{
    public Guid Id { get; }
    public Guid DepartmentId { get; private set; }
    public Guid PositionId { get; private set; }

    private DepartmentPosition(Guid departmentId, Guid positionId)
    {
        DepartmentId = departmentId;
        PositionId = positionId;
        Id = Guid.CreateVersion7();
    }

    private DepartmentPosition() { }

    public static Result<DepartmentPosition, Errors> Create(Guid departmentId, Guid positionId)
    {
        if (departmentId == Guid.Empty)
            return Errorr.Validation(
                "department.position.department.id.is.empty",
                "Id подразделения не может быть пустым",
                nameof(DepartmentId)).ToErrors();

        if (positionId == Guid.Empty)
            return Errorr.Validation(
                "department.position.position.id.is.empty",
                "Id должности не может быть пустым",
                nameof(PositionId)).ToErrors();

        return Result.Success<DepartmentPosition, Errors>(
            new DepartmentPosition(departmentId, positionId));
    }
}