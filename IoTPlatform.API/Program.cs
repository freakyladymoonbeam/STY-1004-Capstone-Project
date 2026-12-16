using Microsoft.EntityFrameworkCore;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Application.Services;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.Infrastructure.Repositories;
using IoTPlatform.Infrastructure.SeedData;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString(
    "IoTPlatformDb");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "The database connection string 'IoTPlatformDb' is not configured.");
}

builder.Services.AddDbContext<IoTPlatformDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IDeviceAssetRepository, DeviceAssetRepository>();
builder.Services.AddScoped<IAlertRuleRepository, AlertRuleRepository>();
builder.Services.AddScoped<IMaintenanceLogRepository, MaintenanceLogRepository>();
builder.Services.AddScoped<ITelemetryMetricRepository, TelemetryMetricRepository>();
builder.Services.AddScoped<IDeviceAssetService, DeviceAssetService>();
builder.Services.AddScoped<ITelemetryMetricService, TelemetryMetricService>();
builder.Services.AddScoped<IAlertRuleService, AlertRuleService>();
builder.Services.AddScoped<IMaintenanceLogService, MaintenanceLogService>();

var app = builder.Build();

// Apply database migrations only when explicitly enabled.
// Docker Compose will enable this for the containerized API.
if (builder.Configuration.GetValue<bool>("Database:ApplyMigrations"))
{
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<IoTPlatformDbContext>();

    await dbContext.Database.MigrateAsync();
}

// Load sample data only when explicitly enabled.
if (builder.Configuration.GetValue<bool>("Database:SeedData"))
{
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<IoTPlatformDbContext>();

    var dataDirectory = Path.Combine(
        AppContext.BaseDirectory,
        "SeedData",
        "Data");

    await DatabaseSeeder.SeedAsync(
        dbContext,
        dataDirectory);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

public partial class Program { }