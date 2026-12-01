namespace DirectoryService.Application;
using Shared;

public static partial class DepartmentLocationErrorr
{
    public static Errors DepartmentLocationNotFound(Guid departmentId) => Errorr.NotFound(
        "department.location.not.found",
        $"Department with ID '{departmentId}' not found.");

    public static Errors LocationDepartmentNotFound(Guid locationId) => Errorr.NotFound(
        "location.department.not.found",
        $"Location with ID '{locationId}' not found.");

    public static Errors ExistsConflictRequestException(Guid departmentId, Guid locationId) => Errorr.Conflict(
        "exists.conflict",
        $"Link between Department with ID '{departmentId}' and Location with ID '{locationId}' already exists.");

    public static Errors LinkNotFoundRequestException(Guid departmentId, Guid locationId) => Errorr.NotFound(
        "link.not.found",
        $"Link between Department with ID '{departmentId}' and Location with ID '{locationId}' not found.");
}