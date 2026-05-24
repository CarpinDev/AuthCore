using AuthCore.Application.Abstractions.Responses;

namespace AuthCore.Application.Responses;

public sealed record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    string? TraceId) : IResponse
{
    public static ApiResponse<T> Ok(
        T data,
        string message = Shared.Constants.ApiMessage._200_OperationCompletedSuccessfully,
        string? traceId = null) =>
        new(true, message, data, traceId);

    public static ApiResponse<T> Fail(
        string message,
        string? traceId = null) =>
        new(false, message, default, traceId);
}