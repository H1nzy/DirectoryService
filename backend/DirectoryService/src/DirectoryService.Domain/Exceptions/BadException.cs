using System.Text.Json;
using Shared;

namespace DirectoryService.Domain;

public class BadException : Exception 
{
    public BadException(Errors Errorr) : base(JsonSerializer.Serialize(Errorr))
    {
        
    }
    
}