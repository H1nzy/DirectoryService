namespace DirectoryService.Domain;
public class DepartmentLocationValidationException : BadException
{
    public DepartmentLocationValidationException(Guid locationId): base(DepartmentErrorr.DepartmentLocation.ValidationException(locationId))
    {
        
    }
}

public class DepartmentLocationIdValidationException : BadException
{
    public DepartmentLocationIdValidationException(Guid departmentId): base(DepartmentErrorr.DepartmentLocationId.ValidationException(departmentId))
    {
        
    }
}