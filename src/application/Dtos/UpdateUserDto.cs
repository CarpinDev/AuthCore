namespace AuthCore.Application.Dtos;

public sealed record UpdateUserDto(
    string Id,
    string? Username,
    string? Email,
    string UpdatedBy);
