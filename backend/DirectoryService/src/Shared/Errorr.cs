namespace Shared;
using System.Text.Json.Serialization;
public record Errorr
{
    public static Errorr None { get; } = new Errorr(string.Empty, string.Empty, ErrorType.NONE, null);
    public string Code {get; }
    public string Message {get; }
    public ErrorType Type {get; }
    public string? InvalidField {get;}

    [JsonConstructor]
    private Errorr(string code, string message, ErrorType type, string? invalidfield = null)
    {
        Code = code;
        Message = message;
        Type = type;
        InvalidField = invalidfield;
    }

    public static Errorr NotFound(string? code, string message)
        => new(code ?? "record.not.found", message, ErrorType.NOTFOUND);
    
    public static Errorr Validation(string? code, string message, string? invalidField = null)
        => new(code ?? "value.is.invalid", message, ErrorType.VALIDATION, invalidField);
    public static Errorr Conflict(string? code, string message)
        => new(code ??"value.is.conflict", message, ErrorType.CONFLICT);
    public static Errorr Errors(string? code, string message)
        => new(code ?? "Errors", message, ErrorType.Errors);

    public Errorr WithInvalidField(string invalidField) =>
    new(Code, Message, Type, invalidField);

     public Errors ToErrors() => this;
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ErrorType
{
    NONE,
    VALIDATION,
    NOTFOUND,
    Errors,
    CONFLICT,
}