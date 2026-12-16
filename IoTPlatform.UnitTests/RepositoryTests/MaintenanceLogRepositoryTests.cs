using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.Infrastructure.Repositories;

namespace IoTPlatform.UnitTests.RepositoryTests;

[TestClass]
public class MaintenanceLogRepositoryTests
{
    private static async Task<(SqliteConnection, IoTPlatformDbContext)>
        CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IoTPlatformDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new IoTPlatformDbContext(options);
        await context.Database.EnsureCreatedAsync();

        return (connection, context);
    }

    private static async Task<DeviceAsset> CreateDeviceAsync(
        IoTPlatformDbContext context,
        string serialNumber)
    {
        var repository = new DeviceAssetRepository(context);

        var device = new DeviceAsset(
            serialNumber,
            "Test Sensor",
            DateTime.UtcNow);

        await repository.AddAsync(device);

        return device;
    }

    [TestMethod]
    public async Task AddAsync_ThenGetByIdAsync_ShouldReturnLog()
    {
        var (connection, context) = await CreateDatabaseAsync();

        await using (context)
        using (connection)
        {
            var device = await CreateDeviceAsync(
                context, "DEV-11111");

            var repository = new MaintenanceLogRepository(context);

            var maintenanceDate = new DateTime(2026, 12, 15, 10, 0, 0);

            var log = new MaintenanceLog(
                device.Id,
                maintenanceDate,
                "Alex Morgan",
                "Routine inspection completed.");

            await repository.AddAsync(log);

            context.ChangeTracker.Clear();

            var savedLog = await repository.GetByIdAsync(log.Id);

            Assert.IsNotNull(savedLog);
            Assert.AreEqual(log.Id, savedLog.Id);
            Assert.AreEqual(device.Id, savedLog.DeviceAssetId);
            Assert.AreEqual(maintenanceDate, savedLog.MaintenanceDate);
            Assert.AreEqual("Alex Morgan", savedLog.Technician);
            Assert.AreEqual("Routine inspection completed.", savedLog.Notes);
        }
    }

    [TestMethod]
    public async Task GetAllAsync_ShouldReturnAllLogs()
    {
        var (connection, context) = await CreateDatabaseAsync();

        await using (context)
        using (connection)
        {
            var device = await CreateDeviceAsync(
                context, "DEV-22222");

            var repository = new MaintenanceLogRepository(context);

            await repository.AddAsync(new MaintenanceLog(
                device.Id,
                DateTime.UtcNow,
                "Alex Morgan",
                "First inspection."));

            await repository.AddAsync(new MaintenanceLog(
                device.Id,
                DateTime.UtcNow,
                "Jordan Lee",
                "Second inspection."));

            var logs = (await repository.GetAllAsync()).ToList();

            Assert.HasCount(2, logs);
        }
    }

    [TestMethod]
    public async Task GetByDeviceAssetIdAsync_ShouldReturnMatchingLogs()
    {
        var (connection, context) = await CreateDatabaseAsync();

        await using (context)
        using (connection)
        {
            var device1 = await CreateDeviceAsync(
                context, "DEV-33333");

            var device2 = await CreateDeviceAsync(
                context, "DEV-44444");

            var repository = new MaintenanceLogRepository(context);

            await repository.AddAsync(new MaintenanceLog(
                device1.Id,
                DateTime.UtcNow,
                "Alex Morgan",
                "Inspection A."));

            await repository.AddAsync(new MaintenanceLog(
                device1.Id,
                DateTime.UtcNow,
                "Jordan Lee",
                "Inspection B."));

            await repository.AddAsync(new MaintenanceLog(
                device2.Id,
                DateTime.UtcNow,
                "Sam Taylor",
                "Inspection C."));

            var logs = (await repository
                .GetByDeviceAssetIdAsync(device1.Id)).ToList();

            Assert.HasCount(2, logs);

            Assert.IsTrue(logs.All(
                log => log.DeviceAssetId == device1.Id));
        }
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldPersistExistingLog()
    {
        var (connection, context) = await CreateDatabaseAsync();

        await using (context)
        using (connection)
        {
            var device = await CreateDeviceAsync(
                context, "DEV-55555");

            var repository = new MaintenanceLogRepository(context);

            var log = new MaintenanceLog(
                device.Id,
                DateTime.UtcNow,
                "Alex Morgan",
                "Routine inspection.");

            await repository.AddAsync(log);

            context.ChangeTracker.Clear();

            var savedLog = await repository.GetByIdAsync(log.Id);

            Assert.IsNotNull(savedLog);

            await repository.UpdateAsync(savedLog);

            context.ChangeTracker.Clear();

            var updatedLog = await repository.GetByIdAsync(log.Id);

            Assert.IsNotNull(updatedLog);
            Assert.AreEqual("Alex Morgan", updatedLog.Technician);
            Assert.AreEqual("Routine inspection.", updatedLog.Notes);
        }
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldRemoveLog()
    {
        var (connection, context) = await CreateDatabaseAsync();

        await using (context)
        using (connection)
        {
            var device = await CreateDeviceAsync(
                context, "DEV-66666");

            var repository = new MaintenanceLogRepository(context);

            var log = new MaintenanceLog(
                device.Id,
                DateTime.UtcNow,
                "Alex Morgan",
                "Inspection completed.");

            await repository.AddAsync(log);

            await repository.DeleteAsync(log.Id);

            context.ChangeTracker.Clear();

            var deletedLog = await repository.GetByIdAsync(log.Id);

            Assert.IsNull(deletedLog);
        }
    }
}