
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Application.UseCases.CreateProductMapping;
using TechnicalTest.Application.UseCases.GetProductMapping;
using TechnicalTest.Application.UseCases.GetProductMappings;
using TechnicalTest.Application.UseCases.ResolveProductMappings;
using TechnicalTest.Infrastructure.Persistence;
using TechnicalTest.Infrastructure.Repositories;

namespace TechnicalTest.API.Extensions;

public static class DependencyInjection
{
    // Registers application services and infrastructure services with the dependency injection container.
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<CreateProductMappingUseCase>();
        services.AddScoped<GetProductMappingUseCase>();
        services.AddScoped<GetProductMappingsUseCase>();
        services.AddScoped<ResolveProductMappingsUseCase>();

        return services;
    }

    // Registers infrastructure services with the dependency injection container, including the AppDbContext and repositories.
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IProductMappingRepository, ProductMappingRepository>();
        services.AddScoped<IPosProductRepository, PosProductRepository>();

        return services;
    }
}
