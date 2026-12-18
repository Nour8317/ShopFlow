namespace ShopFlow.Identity.Domain.Entities;

/// <summary>
/// A registered ShopFlow account. Plain domain entity: no EF Core, no ASP.NET Core Identity, no HTTP.
/// The password is only ever held as an already-computed hash.
/// </summary>
public sealed class User
{
    private User()
    {
        // EF Core materialization.
    }

    public User(string email, string passwordHash, DateTimeOffset createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));
        }

        Id = Guid.NewGuid();
        Email = email.Trim();
        NormalizedEmail = NormalizeEmail(Email);
        PasswordHash = passwordHash;
        SecurityStamp = NewSecurityStamp();
        EmailConfirmed = false;
        LockoutEnabled = true;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string NormalizedEmail { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool EmailConfirmed { get; private set; }
    public string SecurityStamp { get; private set; } = string.Empty;
    public DateTimeOffset? LockoutEnd { get; private set; }
    public bool LockoutEnabled { get; private set; }
    public int AccessFailedCount { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    public static string NormalizeEmail(string email) => email.Trim().ToUpperInvariant();

    public bool IsLockedOut(DateTimeOffset utcNow) =>
        LockoutEnabled && LockoutEnd is not null && LockoutEnd > utcNow;

    public void RecordFailedLogin(DateTimeOffset utcNow, int maxFailedAccessAttempts, TimeSpan lockoutDuration)
    {
        if (maxFailedAccessAttempts <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxFailedAccessAttempts));
        }

        AccessFailedCount++;

        if (AccessFailedCount >= maxFailedAccessAttempts)
        {
            LockoutEnd = utcNow.Add(lockoutDuration);
            AccessFailedCount = 0;
        }
    }

    public void ResetFailedLogins()
    {
        AccessFailedCount = 0;
        LockoutEnd = null;
    }

    public void ConfirmEmail()
    {
        if (EmailConfirmed)
        {
            return;
        }

        EmailConfirmed = true;
        SecurityStamp = NewSecurityStamp();
    }

    public void ChangePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
        {
            throw new ArgumentException("Password hash is required.", nameof(newPasswordHash));
        }

        PasswordHash = newPasswordHash;
        SecurityStamp = NewSecurityStamp();
        ResetFailedLogins();
    }

    private static string NewSecurityStamp() => Guid.NewGuid().ToString("N");
}
