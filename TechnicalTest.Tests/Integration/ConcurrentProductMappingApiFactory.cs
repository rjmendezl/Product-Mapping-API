using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TechnicalTest.Infrastructure.Persistence;

namespace TechnicalTest.Tests.Integration;

public class ConcurrentProductMappingApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseDirectory =
        Path.Combine(
            Path.GetTempPath(),
            $"product-mapping-concurrency-{Guid.NewGuid():N}");

    public ConcurrentProductMappingApiFactory()
    {
        Directory.CreateDirectory(_databaseDirectory);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            var databasePath = Path.Combine(
                _databaseDirectory,
                "concurrency-test.db");

            services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(
                $"Data Source={databasePath};Default Timeout=30;Pooling=False"));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing && Directory.Exists(_databaseDirectory))
        {
            Directory.Delete(_databaseDirectory, recursive: true);
        }
    }
}