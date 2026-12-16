using Microsoft.EntityFrameworkCore;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Application.Services;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<IoTPlatformDbContext>(options =>
    options.UseSqlServer(
        @"Server=(localdb)\MSSQLLocalDB;Database=IoTPlatformDb;Trusted_Connection=True;TrustServerCertificate=True;"));

builder.Services.AddScoped<IDeviceAssetRepository, DeviceAssetRepository>();
builder.Services.AddScoped<IAlertRuleRepository, AlertRuleRepository>();
builder.Services.AddScoped<IMaintenanceLogRepository, MaintenanceLogRepository>();
builder.Services.AddScoped<ITelemetryMetricRepository, TelemetryMetricRepository>();
builder.Services.AddScoped<IDeviceAssetService, DeviceAssetService>();
builder.Services.AddScoped<ITelemetryMetricService, TelemetryMetricService>();
builder.Services.AddScoped<IAlertRuleService, AlertRuleService>();
builder.Services.AddScoped<IMaintenanceLogService, MaintenanceLogService>();

var app = builder.Build();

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