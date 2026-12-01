using Shared;
namespace DirectoryService.Web;

public sealed class ErrorsResult : IResult
{
    private readonly Errors _Errors;

    public ErrorsResult(Errorr error)
    {
        _Errors = error.ToErrors();
    }
    public ErrorsResult(Errors Errors)
    {
        _Errors = Errors;
    }

    public Task ExecuteAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        if (!_Errors.Any())
        {
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            return httpContext.Response.WriteAsJsonAsync(Envelope.Error(_Errors));
        }

        var distinctErrorTypes = _Errors
            .Select(x => x.Type)
            .Distinct()
            .ToList();
        int statusCode = distinctErrorTypes.Count > 1
            ? StatusCodes.Status500InternalServerError
            : GetStatusCodeForErrorType(distinctErrorTypes[0]);
        var envelope = Envelope.Error(_Errors);
        httpContext.Response.StatusCode = statusCode;
        return httpContext.Response.WriteAsJsonAsync(envelope);
    }

    private static int GetStatusCodeForErrorType(ErrorType errorType) => errorType switch
    {
        ErrorType.VALIDATION => StatusCodes.Status400BadRequest,
        ErrorType.NOTFOUND => StatusCodes.Status404NotFound,
        ErrorType.CONFLICT => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status500InternalServerError
    };
}