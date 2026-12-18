namespace ShopFlow.Identity.Domain.Entities;

/// <summary>Join entity: assigns a role to a user.</summary>
public sealed class UserRole
{
    private UserRole()
    {
        // EF Core materialization.
    }

    public UserRole(Guid userId, Guid roleId)
    {
        UserId = userId;
        RoleId = roleId;
    }

    public Guid UserId { get; private set; }
    public Guid RoleId { get; private set; }

    public User User { get; private set; } = null!;
    public Role Role { get; private set; } = null!;
}
