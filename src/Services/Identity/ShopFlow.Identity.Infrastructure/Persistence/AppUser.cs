using Microsoft.AspNetCore.Identity;

namespace ShopFlow.Identity.Infrastructure.Persistence;

/// <summary>
/// The Identity user for ShopFlow. Identity provides id, email, normalized email,
/// password hash, email confirmed flag, security stamp, lockout fields, etc.
/// We only add what Identity does not already give us.
/// </summary>
public sealed class AppUser : IdentityUser<Guid>
{
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
