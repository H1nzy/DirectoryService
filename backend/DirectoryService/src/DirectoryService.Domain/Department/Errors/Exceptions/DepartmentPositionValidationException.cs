namespace DirectoryService.Domain;
public class DepartmentPositionValidationException : BadException
{
    public DepartmentPositionValidationException(Guid positionId): base(DepartmentErrorr.DepartmentPosition.ValidationException(positionId))
    {
        
    }
}

public class DepartmentPositionIdValidationException : BadException
{
    public DepartmentPositionIdValidationException(Guid departmentId): base(DepartmentErrorr.DepartmentPositionId.ValidationException(departmentId))
    {
        
    }
}