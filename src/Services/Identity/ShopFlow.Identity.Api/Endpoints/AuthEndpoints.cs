using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using ShopFlow.Identity.Api.Endpoints.Auth;

namespace ShopFlow.Identity.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/auth")
            .WithTags("Auth");

        RegisterEndpoint.Map(group);

        return endpoints;
    }
}
