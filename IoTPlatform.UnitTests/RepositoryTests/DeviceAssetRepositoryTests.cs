using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.Infrastructure.Repositories;

namespace IoTPlatform.UnitTests.RepositoryTests;

[TestClass]
public class DeviceAssetRepositoryTests
{
    [TestMethod]
    public async Task AddAsync_ThenGetByIdAsync_ShouldReturnDevice()
    {
        // Create a temporary SQLite database in memory.
        using var connection = new SqliteConnection(
            "DataSource=:memory:");

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new IoTPlatformDbContext(options);

        // Create the database schema.
        await context.Database.EnsureCreatedAsync();

        var repository = new DeviceAssetRepository(context);

        // Arrange: Create a valid device.
        var device = new DeviceAsset(
            "DEV-12345",
            "Test Temperature Sensor",
            DateTime.UtcNow);

        // Act: Save the device.
        await repository.AddAsync(device);

        // Retrieve the saved device.
        var savedDevice = await repository.GetByIdAsync(device.Id);

        // Assert: Verify the repository returned the correct device.
        Assert.IsNotNull(savedDevice);
        Assert.AreEqual(device.Id, savedDevice.Id);
        Assert.AreEqual("DEV-12345", savedDevice.SerialNumber);
        Assert.AreEqual("Test Temperature Sensor", savedDevice.Name);
    }

    [TestMethod]
    public async Task GetAllAsync_ShouldReturnAllDevices()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new IoTPlatformDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var repository = new DeviceAssetRepository(context);

        await repository.AddAsync(new DeviceAsset(
            "DEV-11111", "Sensor A", DateTime.UtcNow));

        await repository.AddAsync(new DeviceAsset(
            "DEV-22222", "Sensor B", DateTime.UtcNow));

        var devices = (await repository.GetAllAsync()).ToList();

        Assert.HasCount(2, devices);
    }

    [TestMethod]
    public async Task GetBySerialNumberAsync_ShouldReturnMatchingDevice()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new IoTPlatformDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var repository = new DeviceAssetRepository(context);

        await repository.AddAsync(new DeviceAsset(
            "DEV-33333", "Pressure Sensor", DateTime.UtcNow));

        var device = await repository.GetBySerialNumberAsync("DEV-33333");

        Assert.IsNotNull(device);
        Assert.AreEqual("Pressure Sensor", device.Name);
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldPersistStatusChange()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new IoTPlatformDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var repository = new DeviceAssetRepository(context);

        var device = new DeviceAsset(
            "DEV-44444", "Flow Sensor", DateTime.UtcNow);

        await repository.AddAsync(device);

        device.ChangeStatus(IoTPlatform.Domain.Enums.DeviceStatus.Active);

        await repository.UpdateAsync(device);

        // Clear tracked entities to force a fresh database read.
        context.ChangeTracker.Clear();

        var updatedDevice = await repository.GetByIdAsync(device.Id);

        Assert.IsNotNull(updatedDevice);
        Assert.AreEqual(
            IoTPlatform.Domain.Enums.DeviceStatus.Active,
            updatedDevice.Status);
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldRemoveDevice()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var context = new IoTPlatformDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var repository = new DeviceAssetRepository(context);

        var device = new DeviceAsset(
            "DEV-55555", "Temperature Sensor", DateTime.UtcNow);

        await repository.AddAsync(device);

        await repository.DeleteAsync(device.Id);

        var deletedDevice = await repository.GetByIdAsync(device.Id);

        Assert.IsNull(deletedDevice);
    }
}