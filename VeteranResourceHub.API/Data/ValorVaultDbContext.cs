using Microsoft.EntityFrameworkCore;
using VeteranResourceHub.API.Models;

namespace VeteranResourceHub.API.Data;

public class ValorVaultDbContext : DbContext
{
    public ValorVaultDbContext(DbContextOptions<ValorVaultDbContext> options)
        : base(options)
    {
    }

    public DbSet<VeteranResource> VeteranResources => Set<VeteranResource>();

    public DbSet<ResourceLink> ResourceLinks => Set<ResourceLink>();
}