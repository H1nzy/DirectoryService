using System.Reflection;
using CSharpFunctionalExtensions;
using Shared;
using IResult = Microsoft.AspNetCore.Http.IResult;
using IEndpointMetadataProvider = Microsoft.AspNetCore.Http.Metadata.IEndpointMetadataProvider;

namespace DirectoryService.Web;

public sealed class EndPointResult<TValue> : IResult, IEndpointMetadataProvider
{
    private readonly IResult _result;

    public EndPointResult(Result<TValue, Errorr> result, int successStatusCode = StatusCodes.Status200OK)
    {
        _result = result.IsSuccess
            ? new SuccessResult<TValue>(result.Value, successStatusCode)
            : new ErrorsResult(result.Error);
    }

    public EndPointResult(Result<TValue, Errors> result, int successStatusCode = StatusCodes.Status200OK)
    {
        _result = result.IsSuccess
            ? new SuccessResult<TValue>(result.Value, successStatusCode)
            : new ErrorsResult(result.Error);
    }

    public Task ExecuteAsync(HttpContext httpContext) =>
        _result.ExecuteAsync(httpContext);

    public static implicit operator EndPointResult<TValue>(Result<TValue, Errorr> result) => new(result);
    public static implicit operator EndPointResult<TValue>(Result<TValue, Errors> result) => new(result);

    static void IEndpointMetadataProvider.PopulateMetadata(MethodInfo method, EndpointBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(builder);

        builder.Metadata.Add(new ProducesResponseTypeMetadata(200, typeof(Envelope<TValue>), ["application/json"]));
        builder.Metadata.Add(new ProducesResponseTypeMetadata(201, typeof(Envelope<TValue>), ["application/json"]));
        builder.Metadata.Add(new ProducesResponseTypeMetadata(400, typeof(Envelope<TValue>), ["application/json"]));
        builder.Metadata.Add(new ProducesResponseTypeMetadata(404, typeof(Envelope<TValue>), ["application/json"]));
        builder.Metadata.Add(new ProducesResponseTypeMetadata(409, typeof(Envelope<TValue>), ["application/json"]));
        builder.Metadata.Add(new ProducesResponseTypeMetadata(500, typeof(Envelope<TValue>), ["application/json"]));
    }
}

// Для UnitResult<Errors> / UnitResult<Errorr> (когда UseCase не возвращает TValue)
public sealed class EndPointResult : IResult, IEndpointMetadataProvider
{
    private readonly IResult _result;

    public EndPointResult(UnitResult<Errorr> result, int successStatusCode = StatusCodes.Status200OK)
    {
        _result = result.IsSuccess
            ? new SuccessResult<object?>(null, successStatusCode)
            : new ErrorsResult(result.Error);
    }

    public EndPointResult(UnitResult<Errors> result, int successStatusCode = StatusCodes.Status200OK)
    {
        _result = result.IsSuccess
            ? new SuccessResult<object?>(null, successStatusCode)
            : new ErrorsResult(result.Error);
    }

    public Task ExecuteAsync(HttpContext httpContext) =>
        _result.ExecuteAsync(httpContext);

    public static implicit operator EndPointResult(UnitResult<Errorr> result) => new(result);
    public static implicit operator EndPointResult(UnitResult<Errors> result) => new(result);

    static void IEndpointMetadataProvider.PopulateMetadata(MethodInfo method, EndpointBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(builder);

        builder.Metadata.Add(new ProducesResponseTypeMetadata(200, typeof(Envelope), ["application/json"]));
        builder.Metadata.Add(new ProducesResponseTypeMetadata(201, typeof(Envelope), ["application/json"]));
        builder.Metadata.Add(new ProducesResponseTypeMetadata(400, typeof(Envelope), ["application/json"]));
        builder.Metadata.Add(new ProducesResponseTypeMetadata(404, typeof(Envelope), ["application/json"]));
        builder.Metadata.Add(new ProducesResponseTypeMetadata(409, typeof(Envelope), ["application/json"]));
        builder.Metadata.Add(new ProducesResponseTypeMetadata(500, typeof(Envelope), ["application/json"]));
    }
}
