using ShopFlow.BuildingBlocks.Auth;
using ShopFlow.Identity.Api.Endpoints;
using ShopFlow.Identity.Application;
using ShopFlow.Identity.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Application: use cases, validators, interfaces.
builder.Services.AddApplication();

// Infrastructure: EF Core, Identity, token services, repositories (coming next).
builder.Services.AddInfrastructure(builder.Configuration);

// Shared JWT validation (BuildingBlocks.Auth). The gateway will use the same call later.
builder.Services.AddShopFlowJwtAuthentication(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "ShopFlow Identity API v1");
        options.DocumentTitle = "ShopFlow Identity API";
    });
}
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "identity" }));

app.MapAuthEndpoints();

app.Run();
