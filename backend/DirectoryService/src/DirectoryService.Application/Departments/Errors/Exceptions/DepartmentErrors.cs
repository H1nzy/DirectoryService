namespace DirectoryService.Application;
using Shared;

public static partial class DepartmentErrorr
{
    public static class Departments
    {
        public static Errors DepartmentConflictRequestException(string name) => Errorr.Conflict(
                    "department.name.conflict",
                    $"Department with name '{name}' already exists.");
        public static Errors DepartmentNotFoundRequestException(Guid id, string name) => Errorr.NotFound(
                    "department.name.and.id.not.found",
                    $"Department  with name '{name}' and id '{id}' not found.");
            
        public static Errors DepartmentParentNotFoundRequestException(Guid id) => Errorr.NotFound(
                    "department.parent.not.found",
                    $"ParentDepartment with id '{id}' not found.");
        public static Errors DepartmentSlugConflictRequestException(string slug , Guid id) => Errorr.Conflict(
                    "department.slug.conflict",
                    $"Department with slug '{slug}' already exists (conflicts with updating department id '{id}').");
        public static Errors DepartmentLocationsNotFoundRequestException(IReadOnlyCollection<Guid> ids) => Errorr.NotFound(
                    "department.locations.not.found",
                    $"Locations with ids '{string.Join(", ", ids)}' not found.");
                    
    }
}