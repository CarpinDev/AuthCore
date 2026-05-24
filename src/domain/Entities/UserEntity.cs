using AuthCore.Domain.Helpers;

namespace AuthCore.Domain.Entities;

public class User : AudEntity
{
    public required string Id { get; init; }

    public required string Username { get; set; }

    public required string Email { get; set; }

    public required TableStates State { get; set; } = TableStates.Active;

}