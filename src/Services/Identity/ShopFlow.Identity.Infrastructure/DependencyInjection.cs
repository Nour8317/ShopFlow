using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopFlow.Identity.Domain.Entities;
using ShopFlow.Identity.Infrastructure.Persistence;

namespace ShopFlow.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("IdentityDatabase");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'IdentityDatabase' is not configured. Set it with user secrets.");
        }

        services.AddDbContext<IdentityDbContext>(options =>
            options.UseNpgsql(connectionString));

        // We own users, roles, validation and token issuance. We only reuse ASP.NET Core's
        // PasswordHasher<T> so password hashing stays battle-tested (PBKDF2 with a random salt).
        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

        return services;
    }
}
