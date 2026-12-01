namespace DirectoryService.Application;
using Shared;

public class DepartmentLocationNotFoundRequestException : NotFoundRequestException
{
    public DepartmentLocationNotFoundRequestException(Guid departmentId) : base(DepartmentLocationErrorr.DepartmentLocationNotFound(departmentId))
    {
        
    }
}

public class LocationDepartmentNotFoundRequestException : NotFoundRequestException
{
    public LocationDepartmentNotFoundRequestException(Guid locationId) : base(DepartmentLocationErrorr.LocationDepartmentNotFound(locationId))
    {
        
    }
}

public class ExistsConflictRequestException : ConflictRequestException
{
    public ExistsConflictRequestException(Guid departmentId, Guid locationId) : base(DepartmentLocationErrorr.ExistsConflictRequestException(departmentId, locationId))
    {
        
    }
}

public class LinkNotFoundRequestException : NotFoundRequestException
{
    public LinkNotFoundRequestException(Guid departmentId, Guid locationId) : base(DepartmentLocationErrorr.LinkNotFoundRequestException(departmentId, locationId))
    {
        
    }
}