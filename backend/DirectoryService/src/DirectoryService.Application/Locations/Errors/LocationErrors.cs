namespace DirectoryService.Application;
using Shared;

public static partial class LocationErrorr
{
    public static class Locations
    {
        public static Errors LocationConflictRequestException(string name) => Errorr.Conflict(
                    "location.name.conflict",
                    $"Location with name '{name}' already exists.");
        public static Errors LocationNotFoundRequestException(Guid id, string name) => Errorr.NotFound(
                    "location.name.and.id.not.found",
                    $"Location with name '{name}' and id '{id}' not found.");
    }
}