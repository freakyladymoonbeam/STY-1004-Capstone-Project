using Microsoft.EntityFrameworkCore;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.Infrastructure.SeedData.Models;

namespace IoTPlatform.Infrastructure.SeedData;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        IoTPlatformDbContext context,
        string dataDirectory)
    {
        // Read all four JSON files before changing the database.
        var devices = await LoadRequiredAsync<DeviceSeedModel>(
            dataDirectory, "devices.json");

        var telemetry = await LoadRequiredAsync<TelemetrySeedModel>(
            dataDirectory, "telemetry.json");

        var alertRules = await LoadRequiredAsync<AlertRuleSeedModel>(
            dataDirectory, "alert-rules.json");

        var maintenanceLogs = await LoadRequiredAsync<MaintenanceLogSeedModel>(
            dataDirectory, "maintenance-logs.json");

        // Use one transaction so partial seeding is rolled back.
        await using var transaction =
            await context.Database.BeginTransactionAsync();

        // Create devices first because the other records depend on them.
        foreach (var item in devices)
        {
            var exists = await context.DeviceAssets.AnyAsync(
                d => d.SerialNumber == item.SerialNumber);

            if (!exists)
            {
                context.DeviceAssets.Add(new DeviceAsset(
                    item.SerialNumber,
                    item.Name,
                    item.InstalledDate));
            }
        }

        await context.SaveChangesAsync();

        // Resolve database-generated IDs using device serial numbers.
        var deviceIds = await context.DeviceAssets
            .AsNoTracking()
            .ToDictionaryAsync(d => d.SerialNumber, d => d.Id);

        foreach (var item in telemetry)
        {
            var deviceId = ResolveDeviceId(
                deviceIds, item.DeviceSerialNumber);

            var exists = await context.TelemetryMetrics.AnyAsync(m =>
                m.DeviceAssetId == deviceId &&
                m.MetricName == item.MetricName &&
                m.Timestamp == item.Timestamp);

            if (!exists)
            {
                context.TelemetryMetrics.Add(new TelemetryMetric(
                    deviceId,
                    item.MetricName,
                    item.Value,
                    item.Timestamp));
            }
        }

        foreach (var item in alertRules)
        {
            var deviceId = ResolveDeviceId(
                deviceIds, item.DeviceSerialNumber);

            var exists = await context.AlertRules.AnyAsync(r =>
                r.DeviceAssetId == deviceId &&
                r.RuleName == item.RuleName);

            if (!exists)
            {
                context.AlertRules.Add(new AlertRule(
                    deviceId,
                    item.RuleName,
                    item.MinValue,
                    item.MaxValue));
            }
        }

        foreach (var item in maintenanceLogs)
        {
            var deviceId = ResolveDeviceId(
                deviceIds, item.DeviceSerialNumber);

            var exists = await context.MaintenanceLogs.AnyAsync(m =>
                m.DeviceAssetId == deviceId &&
                m.MaintenanceDate == item.MaintenanceDate &&
                m.Technician == item.Technician &&
                m.Notes == item.Notes);

            if (!exists)
            {
                context.MaintenanceLogs.Add(new MaintenanceLog(
                    deviceId,
                    item.MaintenanceDate,
                    item.Technician,
                    item.Notes));
            }
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static async Task<List<T>> LoadRequiredAsync<T>(
        string dataDirectory,
        string fileName)
    {
        var path = Path.Combine(dataDirectory, fileName);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Required seed file was not found: {path}");
        }

        return await JsonSeedLoader.LoadAsync<List<T>>(path)
            ?? throw new InvalidOperationException(
                $"Unable to load seed file: {path}");
    }

    private static int ResolveDeviceId(
        Dictionary<string, int> deviceIds,
        string serialNumber)
    {
        if (!deviceIds.TryGetValue(serialNumber, out var id))
        {
            throw new InvalidOperationException(
                $"Seed data references unknown device: {serialNumber}");
        }

        return id;
    }
}