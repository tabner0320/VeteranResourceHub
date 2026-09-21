using Microsoft.EntityFrameworkCore;
using VeteranResourceHub.API.Data;

var builder = WebApplication.CreateBuilder(args);

// =========================================
// SERVICES
// =========================================

builder.Services.AddOpenApi();

builder.Services.AddDbContext<ValorVaultDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("ValorVaultDatabase")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// =========================================
// DATABASE INITIALIZATION
// =========================================

using (var scope = app.Services.CreateScope())
{
    var dbContext =
        scope.ServiceProvider.GetRequiredService<ValorVaultDbContext>();

    DbInitializer.Seed(dbContext);
}

// =========================================
// HTTP PIPELINE
// =========================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowReactApp");

app.UseHttpsRedirection();

// =========================================
// API ENDPOINTS
// =========================================

// GET all veteran resource categories
app.MapGet("/api/resources", async (ValorVaultDbContext db) =>
{
    var resources = await db.VeteranResources
        .Include(resource => resource.Links)
        .OrderBy(resource => resource.Id)
        .ToListAsync();

    return Results.Ok(resources);
})
.WithName("GetResources");

// GET one veteran resource category by ID
app.MapGet("/api/resources/{id:int}", async (
    int id,
    ValorVaultDbContext db) =>
{
    var resource = await db.VeteranResources
        .Include(resource => resource.Links)
        .FirstOrDefaultAsync(resource => resource.Id == id);

    if (resource is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(resource);
})
.WithName("GetResourceById");

// =========================================
// START APPLICATION
// =========================================

app.Run();