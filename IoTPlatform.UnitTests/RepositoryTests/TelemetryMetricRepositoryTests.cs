using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.Infrastructure.Repositories;

namespace IoTPlatform.UnitTests.RepositoryTests;

[TestClass]
public class TelemetryMetricRepositoryTests
{
    [TestMethod]
    public async Task AddAsync_ThenGetByIdAsync_ShouldReturnMetric()
    {
        // Create an isolated SQLite database in memory.
        using var connection = new SqliteConnection(
            "DataSource=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new IoTPlatformDbContext(options);

        await context.Database.EnsureCreatedAsync();

        // Create a device for the telemetry measurement.
        var deviceRepository = new DeviceAssetRepository(context);

        var device = new DeviceAsset(
            "DEV-12345",
            "Pressure Sensor",
            DateTime.UtcNow);

        await deviceRepository.AddAsync(device);

        // Create the telemetry repository.
        var repository = new TelemetryMetricRepository(context);

        var timestamp = DateTime.UtcNow;

        var metric = new TelemetryMetric(
            device.Id,
            "Pressure",
            45.7,
            timestamp);

        // Save the telemetry measurement.
        await repository.AddAsync(metric);

        // Clear tracked entities to force a database read.
        context.ChangeTracker.Clear();

        // Retrieve the saved measurement.
        var savedMetric = await repository.GetByIdAsync(metric.Id);

        // Verify the saved values.
        Assert.IsNotNull(savedMetric);

        Assert.AreEqual(metric.Id, savedMetric.Id);
        Assert.AreEqual(device.Id, savedMetric.DeviceAssetId);
        Assert.AreEqual("Pressure", savedMetric.MetricName);
        Assert.AreEqual(45.7, savedMetric.Value);
        Assert.AreEqual(timestamp, savedMetric.Timestamp);
    }

    [TestMethod]
    public async Task GetAllAsync_ShouldReturnAllMetrics()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new IoTPlatformDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var deviceRepository = new DeviceAssetRepository(context);
        var repository = new TelemetryMetricRepository(context);

        var device = new DeviceAsset(
            "DEV-11111", "Pressure Sensor", DateTime.UtcNow);

        await deviceRepository.AddAsync(device);

        await repository.AddAsync(new TelemetryMetric(
            device.Id, "Pressure", 45.7, DateTime.UtcNow));

        await repository.AddAsync(new TelemetryMetric(
            device.Id, "Pressure", 46.2, DateTime.UtcNow));

        var metrics = (await repository.GetAllAsync()).ToList();

        Assert.HasCount(2, metrics);
    }

    [TestMethod]
    public async Task GetByDeviceAssetIdAsync_ShouldReturnOnlyMatchingMetrics()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new IoTPlatformDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var deviceRepository = new DeviceAssetRepository(context);
        var repository = new TelemetryMetricRepository(context);

        var device1 = new DeviceAsset(
            "DEV-22222", "Pressure Sensor", DateTime.UtcNow);

        var device2 = new DeviceAsset(
            "DEV-33333", "Temperature Sensor", DateTime.UtcNow);

        await deviceRepository.AddAsync(device1);
        await deviceRepository.AddAsync(device2);

        await repository.AddAsync(new TelemetryMetric(
            device1.Id, "Pressure", 45.7, DateTime.UtcNow));

        await repository.AddAsync(new TelemetryMetric(
            device1.Id, "Pressure", 46.2, DateTime.UtcNow));

        await repository.AddAsync(new TelemetryMetric(
            device2.Id, "Temperature", 25.5, DateTime.UtcNow));

        var metrics = (await repository
            .GetByDeviceAssetIdAsync(device1.Id)).ToList();

        Assert.HasCount(2, metrics);

        Assert.IsTrue(metrics.All(
            metric => metric.DeviceAssetId == device1.Id));
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldPersistExistingMetric()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new IoTPlatformDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var deviceRepository = new DeviceAssetRepository(context);
        var repository = new TelemetryMetricRepository(context);

        var device = new DeviceAsset(
            "DEV-44444", "Pressure Sensor", DateTime.UtcNow);

        await deviceRepository.AddAsync(device);

        var metric = new TelemetryMetric(
            device.Id, "Pressure", 45.7, DateTime.UtcNow);

        await repository.AddAsync(metric);

        context.ChangeTracker.Clear();

        var savedMetric = await repository.GetByIdAsync(metric.Id);

        Assert.IsNotNull(savedMetric);

        await repository.UpdateAsync(savedMetric);

        context.ChangeTracker.Clear();

        var updatedMetric = await repository.GetByIdAsync(metric.Id);

        Assert.IsNotNull(updatedMetric);
        Assert.AreEqual(45.7, updatedMetric.Value);
        Assert.AreEqual("Pressure", updatedMetric.MetricName);
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldRemoveMetric()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new IoTPlatformDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var deviceRepository = new DeviceAssetRepository(context);
        var repository = new TelemetryMetricRepository(context);

        var device = new DeviceAsset(
            "DEV-55555", "Pressure Sensor", DateTime.UtcNow);

        await deviceRepository.AddAsync(device);

        var metric = new TelemetryMetric(
            device.Id, "Pressure", 45.7, DateTime.UtcNow);

        await repository.AddAsync(metric);

        await repository.DeleteAsync(metric.Id);

        context.ChangeTracker.Clear();

        var deletedMetric = await repository.GetByIdAsync(metric.Id);

        Assert.IsNull(deletedMetric);
    }
}
