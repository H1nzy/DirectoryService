namespace DirectoryService.Domain;
using Shared;
 public static class DepartmentErrorr
{
    public static class Department
    {
        public static Errors ValidationException() => Errorr.Validation("department.name.is.space", $"Name of department is required.");
    }

    public static class Slug
    {
        public static Errors ValidationException() => Errorr.Validation("department.slug.is.space", $"Slug of department is required.");
    }

    public static class DepartmentParent
    {
        public static Errors ValidationException(Guid id) => Errorr.Validation("department.parent.required", $"Department with id {id} must have a parent department.");
    }

    public static class DepartmentLocation
    {
        public static Errors ValidationException(Guid locationId) => Errorr.Validation(
                    "departmentid.location.required",
                    $"Location with id '{locationId}' should be associated with a valid department.");
    }

    public static class DepartmentLocationId
    {
        public static Errors ValidationException(Guid departmentId) => Errorr.Validation(
                    "department.locationId.required",
                    $"Location id for department '{departmentId}' is required.");
        
    }

    public static class DepartmentPosition
    {
        public static Errors ValidationException(Guid positionId) => Errorr.Validation(
                    "department.position.required",
                    $"Position with id '{positionId}' should be associated with a valid department.");
    }

    public static class DepartmentPositionId
    {
        public static Errors ValidationException(Guid departmentId) => Errorr.Validation(
                    "department.positionId.required",
                    $"Position id for department '{departmentId}' is required.");
        
    }

    public static class DepartmentSlug
    {
        public static Errors ValidationException(string slug) => Errorr.Validation(
                    "department.slug.invalid",
                    $"Slug '{slug}' is invalid for department. Correct format is 2 to 100 characters, only lowercase Latin letters, numbers, and hyphens; the string does not start or end with a hyphen.");
    }
}