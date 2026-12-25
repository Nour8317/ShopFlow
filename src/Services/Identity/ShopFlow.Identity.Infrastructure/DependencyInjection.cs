using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopFlow.Identity.Application.Abstractions;
using ShopFlow.Identity.Domain.Entities;
using ShopFlow.Identity.Infrastructure.Persistence.Repositories;
using ShopFlow.Identity.Infrastructure.Persistence.Security;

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
        services.AddDbContext<IdentityDbContext>(options => options.UseNpgsql(connectionString));
        services.AddSingleton<IPasswordHasher, PasswordHasherAdapter>();
        services.AddScoped<IUserRepository, UserRepository>();
        

        return services;
    }
    
}
