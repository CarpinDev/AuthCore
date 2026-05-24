namespace AuthCore.Application.Abstractions.Responses;

public interface IResponse
{
    bool Success { get; }
    string Message { get; }
    string? TraceId { get; }
}