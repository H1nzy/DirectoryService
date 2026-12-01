namespace DirectoryService.Domain;
public class LocationNameValidationException : BadException
{
    public LocationNameValidationException(string address): base(LocationErrorr.LocationName.ValidationException(address))
    {
        
    }
}

public class LocationAddressValidationException : BadException
{
    public LocationAddressValidationException(string name): base(LocationErrorr.LocationAddress.ValidationException(name))
    {
        
    }
}