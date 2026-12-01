namespace DirectoryService.Domain;
using Shared;
public static class PositionErrorr
{
    public static class PositionName
    {
        public static Errors ValidationException() => Errorr.Validation("position.name.is.space", $"The position has an empty name.");
    }
}