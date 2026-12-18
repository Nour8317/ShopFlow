using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ShopFlow.Identity.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Registers every IValidator<T> in this project (FluentValidation).
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        // Use cases (handlers) and the interfaces they depend on will be registered here
        // as we add them in Features/Auth.
        return services;
    }
}
