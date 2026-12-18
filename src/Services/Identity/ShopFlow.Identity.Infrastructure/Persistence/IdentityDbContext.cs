using Microsoft.EntityFrameworkCore;
using ShopFlow.Identity.Domain.Entities;

namespace ShopFlow.Identity.Infrastructure.Persistence;

/// <summary>
/// EF Core context for the Identity service. Owns the identity_db database only.
/// The domain entities are plain classes; this context and the classes in Configurations
/// describe how they are stored. The domain knows nothing about EF Core.
/// </summary>
public sealed class IdentityDbContext : DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
    }
}
