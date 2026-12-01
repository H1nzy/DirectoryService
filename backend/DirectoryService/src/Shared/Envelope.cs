using System.Text.Json.Serialization;
namespace Shared;

public record Envelope
{
    public object? Result { get; }
    public Errors? Errorr { get; }
    public bool IsError => Errorr != null || (Errorr != null && Errorr.Any());
    public DateTime TimeGenerated { get; }
    [JsonConstructor]
    private Envelope(object? result, Errors? errorr)
    {
        Result = result;
        Errorr = errorr;
        TimeGenerated = DateTime.Now;
    }
    public static Envelope Ok(object? result = null) => new(result, null);
    public static Envelope Error(Errors Errorr) => new(null, Errorr);
}
public record Envelope<T>
{
    public T? Result { get; }
    public Errors? Errorr { get; }
    public bool IsError => Errorr != null || (Errorr != null && Errorr.Any());
    public DateTime TimeGenerated { get; }
    [JsonConstructor]
    private Envelope(T? result, Errors? errorr)
    {
        Result = result;
        Errorr = errorr;
        TimeGenerated = DateTime.Now;
    }

    public static Envelope<T> Ok(T? result = default) => new(result, null);
    public static Envelope<T> Error(Errors errorr) => new(default, errorr);
}
