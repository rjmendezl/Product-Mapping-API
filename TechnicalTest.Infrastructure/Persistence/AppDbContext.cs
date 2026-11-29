using Microsoft.EntityFrameworkCore;
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    // Constructor for the AppDbContext class, which initializes the DbContext with the provided options.
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<PosProduct> PosProducts => Set<PosProduct>();

    public DbSet<ProductMapping> ProductMappings => Set<ProductMapping>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from the current assembly
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}