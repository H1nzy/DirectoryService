using CSharpFunctionalExtensions;
using Shared;

namespace DirectoryService.Web;

public static class ResultExtensions
{
    public static EndPointResult<TValue> ToOkResponse<TValue>(this Result<TValue, Errors> result) =>
        new(result, StatusCodes.Status200OK);

    public static EndPointResult<TValue> ToCreatedResponse<TValue>(this Result<TValue, Errors> result) =>
        new(result, StatusCodes.Status201Created);

    public static EndPointResult ToOkResponse(this UnitResult<Errors> result) =>
        new(result, StatusCodes.Status200OK);
}
