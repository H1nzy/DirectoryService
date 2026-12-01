using System.Text.Json;
using Shared;
namespace DirectoryService.Application;
public class ConflictRequestException : Exception
{
    public ConflictRequestException (Errors Errorr) : base(JsonSerializer.Serialize(Errorr))
    {
        
    }
}