namespace DirectoryService.Application;
using Shared;
public class LocationValidationException : BadRequestException
{
    public LocationValidationException(Errors Errorr): base(Errorr)
    {
        
    }
}