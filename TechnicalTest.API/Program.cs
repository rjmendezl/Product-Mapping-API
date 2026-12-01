using Microsoft.EntityFrameworkCore;
using TechnicalTest.Infrastructure.Persistence;
using TechnicalTest.Infrastructure.Persistence.Seed;
using TechnicalTest.API.Extensions;
using TechnicalTest.API.Middleware;
using Microsoft.AspNetCore.Mvc;
using TechnicalTest.API.Contracts.Responses;

var builder = WebApplication.CreateBuilder(args);

// Register controller services.
builder.Services.AddControllers();

// Add services to the container.
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Register the AppDbContext with the dependency injection container, using SQLite as the database provider.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure the API behavior to return a standardized error response for validation errors.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var response = new ErrorResponse
        {
            ErrorCode = "VALIDATION_ERROR",
            Message = "One or more validation errors occurred."
        };

        return new BadRequestObjectResult(response);
    };
});

var app = builder.Build();

// Use the global exception handling middleware to catch and handle exceptions globally.
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Seed the database with initial data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await dbContext.Database.MigrateAsync();

    await DatabaseSeeder.SeedAsync(dbContext);
}

// Map controllers
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

// Partial Program class to allow for unit testing of the Program class.
public partial class Program { }