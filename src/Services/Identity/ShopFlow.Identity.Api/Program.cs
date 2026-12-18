using Microsoft.EntityFrameworkCore;
using ShopFlow.BuildingBlocks.Auth;
using ShopFlow.Identity.Application;
using ShopFlow.Identity.Infrastructure;
using ShopFlow.Identity.Infrastructure.Persistence;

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

    // Development only: apply pending migrations when the API starts.
    // In production, migrations should run as a separate deployment step.
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>();
    dbContext.Database.Migrate();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "identity" }));

app.Run();
