using AuthCore.Domain.Helpers;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public static class AudEntityConfiguration
{
    public static void ConfigureAuditable<TEntity>(EntityTypeBuilder<TEntity> builder)
        where TEntity : AudEntity
    {
        builder.Property(x => x.CreatedBy)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedBy)
            .HasMaxLength(256);

        builder.Property(x => x.UpdatedAtUtc);
    }
}