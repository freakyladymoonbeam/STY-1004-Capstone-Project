using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.Infrastructure.Repositories;

namespace IoTPlatform.UnitTests.RepositoryTests;

[TestClass]
public class AlertRuleRepositoryTests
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
    public async Task AddAsync_ThenGetByIdAsync_ShouldReturnRule()
    {
        var (connection, context) = await CreateDatabaseAsync();

        await using (context)
        using (connection)
        {
            var device = await CreateDeviceAsync(
                context, "DEV-11111");

            var repository = new AlertRuleRepository(context);

            var rule = new AlertRule(
                device.Id,
                "Temperature Limits",
                10,
                100);

            await repository.AddAsync(rule);

            context.ChangeTracker.Clear();

            var savedRule = await repository.GetByIdAsync(rule.Id);

            Assert.IsNotNull(savedRule);
            Assert.AreEqual(rule.Id, savedRule.Id);
            Assert.AreEqual(device.Id, savedRule.DeviceAssetId);
            Assert.AreEqual("Temperature Limits", savedRule.RuleName);
            Assert.AreEqual(10.0, savedRule.MinValue);
            Assert.AreEqual(100.0, savedRule.MaxValue);
        }
    }

    [TestMethod]
    public async Task GetAllAsync_ShouldReturnAllRules()
    {
        var (connection, context) = await CreateDatabaseAsync();

        await using (context)
        using (connection)
        {
            var device = await CreateDeviceAsync(
                context, "DEV-22222");

            var repository = new AlertRuleRepository(context);

            await repository.AddAsync(new AlertRule(
                device.Id, "Temperature", 10, 100));

            await repository.AddAsync(new AlertRule(
                device.Id, "Pressure", 20, 80));

            var rules = (await repository.GetAllAsync()).ToList();

            Assert.HasCount(2, rules);
        }
    }

    [TestMethod]
    public async Task GetByDeviceAssetIdAsync_ShouldReturnMatchingRules()
    {
        var (connection, context) = await CreateDatabaseAsync();

        await using (context)
        using (connection)
        {
            var device1 = await CreateDeviceAsync(
                context, "DEV-33333");

            var device2 = await CreateDeviceAsync(
                context, "DEV-44444");

            var repository = new AlertRuleRepository(context);

            await repository.AddAsync(new AlertRule(
                device1.Id, "Temperature", 10, 100));

            await repository.AddAsync(new AlertRule(
                device1.Id, "Pressure", 20, 80));

            await repository.AddAsync(new AlertRule(
                device2.Id, "Humidity", 30, 90));

            var rules = (await repository
                .GetByDeviceAssetIdAsync(device1.Id)).ToList();

            Assert.HasCount(2, rules);

            Assert.IsTrue(rules.All(
                rule => rule.DeviceAssetId == device1.Id));
        }
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldPersistExistingRule()
    {
        var (connection, context) = await CreateDatabaseAsync();

        await using (context)
        using (connection)
        {
            var device = await CreateDeviceAsync(
                context, "DEV-55555");

            var repository = new AlertRuleRepository(context);

            var rule = new AlertRule(
                device.Id,
                "Temperature Limits",
                10,
                100);

            await repository.AddAsync(rule);

            context.ChangeTracker.Clear();

            var savedRule = await repository.GetByIdAsync(rule.Id);

            Assert.IsNotNull(savedRule);

            await repository.UpdateAsync(savedRule);

            context.ChangeTracker.Clear();

            var updatedRule = await repository.GetByIdAsync(rule.Id);

            Assert.IsNotNull(updatedRule);
            Assert.AreEqual("Temperature Limits", updatedRule.RuleName);
            Assert.AreEqual(10.0, updatedRule.MinValue);
            Assert.AreEqual(100.0, updatedRule.MaxValue);
        }
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldRemoveRule()
    {
        var (connection, context) = await CreateDatabaseAsync();

        await using (context)
        using (connection)
        {
            var device = await CreateDeviceAsync(
                context, "DEV-66666");

            var repository = new AlertRuleRepository(context);

            var rule = new AlertRule(
                device.Id,
                "Pressure Limits",
                20,
                80);

            await repository.AddAsync(rule);

            await repository.DeleteAsync(rule.Id);

            context.ChangeTracker.Clear();

            var deletedRule = await repository.GetByIdAsync(rule.Id);

            Assert.IsNull(deletedRule);
        }
    }
}