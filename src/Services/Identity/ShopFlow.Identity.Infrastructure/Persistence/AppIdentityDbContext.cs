using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ShopFlow.Identity.Infrastructure.Persistence;

/// <summary>
/// EF Core context for the Identity service. Owns the identity_db database only.
/// The Identity tables are supplied by ASP.NET Core Identity; we add refresh_tokens.
/// </summary>
public sealed class AppIdentityDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options)
        : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Picks up every IEntityTypeConfiguration<T> in this assembly
        // (AppUserConfiguration, RoleConfiguration, UserRoleConfiguration, RefreshTokenConfiguration).
        builder.ApplyConfigurationsFromAssembly(typeof(AppIdentityDbContext).Assembly);
    }
}
