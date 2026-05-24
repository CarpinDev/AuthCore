namespace AuthCore.Application.Dtos;

public sealed record CreateUserDto(
    string Username,
    string Email,
    string CreatedBy);
