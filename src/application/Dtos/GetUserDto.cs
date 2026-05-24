using AuthCore.Domain.Helpers;

namespace AuthCore.Application.Dtos;

public sealed record GetUserDto(
    string Id,
    string Username,
    string Email,
    string CreatedBy,
    DateTime CreatedAtUtc,
    string? UpdatedBy,
    DateTime? UpdatedAtUtc,
    TableStates State);
