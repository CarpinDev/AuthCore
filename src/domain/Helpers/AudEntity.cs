namespace AuthCore.Domain.Helpers;

public class AudEntity
{
    public required string CreatedBy { get; init; }

    public required DateTime CreatedAtUtc { get; init; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}