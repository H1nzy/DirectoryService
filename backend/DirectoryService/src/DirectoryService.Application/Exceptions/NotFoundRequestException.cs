using System.Text.Json;
using Shared;

namespace DirectoryService.Application;
public class NotFoundRequestException : Exception
{
    public NotFoundRequestException(Errors Errorr) : base(JsonSerializer.Serialize(Errorr))
    {

    }
}