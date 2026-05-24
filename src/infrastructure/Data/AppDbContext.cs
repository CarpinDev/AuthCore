using AuthCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthCore.Infrastructure.Data;

public class AuthCoreDbContext : DbContext
{
    public AuthCoreDbContext(DbContextOptions<AuthCoreDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AuthCoreDbContext).Assembly
        );
    }
}