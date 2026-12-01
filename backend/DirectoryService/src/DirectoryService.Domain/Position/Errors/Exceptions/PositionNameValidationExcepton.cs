namespace DirectoryService.Domain;

public class PositionNameValidationException : BadException
{
    public PositionNameValidationException(): base(PositionErrorr.PositionName.ValidationException())
    {
        
    }
}