namespace DirectoryService.Domain;
using Shared;
public static class LocationErrorr
{
    public static class LocationName
    {
        public static Errors ValidationException(string address) => Errorr.Validation("location.name.is.space", $"The location with the address {address} has an empty name.");
    }
    public static class LocationAddress
    {
        public static Errors ValidationException(string name) => Errorr.Validation("location.address.is.space", $"The location with the name {name} has an empty address.");
    }
}