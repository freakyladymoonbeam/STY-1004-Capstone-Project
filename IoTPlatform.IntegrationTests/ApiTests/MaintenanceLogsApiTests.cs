using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.IntegrationTests.Fixtures;

namespace IoTPlatform.IntegrationTests.ApiTests;

[TestClass]
public class MaintenanceLogsApiTests
{
    private static async Task<CustomWebApplicationFactory> CreateFactoryAsync()
    {
        var factory = new CustomWebApplicationFactory();

        try
        {
            using var client = factory.CreateClient();
            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<IoTPlatformDbContext>();

            await context.Database.EnsureCreatedAsync();

            return factory;
        }
        catch
        {
            factory.Dispose();
            throw;
        }
    }

    private static async Task<DeviceAssetDto> CreateDeviceAsync(
        HttpClient client,
        string serialNumber = "DEV-12345")
    {
        var response = await client.PostAsJsonAsync(
            "api/DeviceAssets",
            new CreateDeviceAssetDto
            {
                SerialNumber = serialNumber,
                Name = "Test Pressure Sensor",
                InstalledDate = new DateTime(2026, 12, 15)
            });

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var device = await response.Content
            .ReadFromJsonAsync<DeviceAssetDto>();

        Assert.IsNotNull(device);

        return device;
    }

    private static CreateMaintenanceLogDto CreateLogDto(
        int deviceAssetId,
        string technician = "Alex Morgan",
        string notes = "Routine inspection completed.")
    {
        return new CreateMaintenanceLogDto
        {
            DeviceAssetId = deviceAssetId,
            MaintenanceDate = new DateTime(2026, 12, 15, 10, 0, 0),
            Technician = technician,
            Notes = notes
        };
    }

    [TestMethod]
    public async Task GetAll_WhenDatabaseIsEmpty_ShouldReturnOk()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("api/MaintenanceLogs");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var logs = await response.Content
            .ReadFromJsonAsync<List<MaintenanceLogDto>>();

        Assert.IsNotNull(logs);
        Assert.IsEmpty(logs);
    }

    [TestMethod]
    public async Task Create_WithValidDevice_ShouldReturnCreated()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var response = await client.PostAsJsonAsync(
            "api/MaintenanceLogs",
            CreateLogDto(device.Id));

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var log = await response.Content
            .ReadFromJsonAsync<MaintenanceLogDto>();

        Assert.IsNotNull(log);
        Assert.IsTrue(log.Id > 0);
        Assert.AreEqual(device.Id, log.DeviceAssetId);
        Assert.AreEqual("Alex Morgan", log.Technician);
        Assert.AreEqual("Routine inspection completed.", log.Notes);
        Assert.AreEqual(
            new DateTime(2026, 12, 15, 10, 0, 0),
            log.MaintenanceDate);
    }

    [TestMethod]
    public async Task GetById_WithExistingLog_ShouldReturnOk()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var createResponse = await client.PostAsJsonAsync(
            "api/MaintenanceLogs",
            CreateLogDto(device.Id));

        Assert.AreEqual(HttpStatusCode.Created, createResponse.StatusCode);

        var createdLog = await createResponse.Content
            .ReadFromJsonAsync<MaintenanceLogDto>();

        Assert.IsNotNull(createdLog);

        var response = await client.GetAsync(
            $"api/MaintenanceLogs/{createdLog.Id}");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var log = await response.Content
            .ReadFromJsonAsync<MaintenanceLogDto>();

        Assert.IsNotNull(log);
        Assert.AreEqual(createdLog.Id, log.Id);
        Assert.AreEqual(device.Id, log.DeviceAssetId);
        Assert.AreEqual("Alex Morgan", log.Technician);
    }

    [TestMethod]
    public async Task GetById_WithNonexistentLog_ShouldReturnNotFound()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "api/MaintenanceLogs/999999");

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public async Task GetByDeviceId_ShouldReturnOnlyMatchingLogs()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device1 = await CreateDeviceAsync(client, "DEV-11111");
        var device2 = await CreateDeviceAsync(client, "DEV-22222");

        var response1 = await client.PostAsJsonAsync(
            "api/MaintenanceLogs",
            CreateLogDto(device1.Id, "Alex Morgan", "Inspection A."));

        var response2 = await client.PostAsJsonAsync(
            "api/MaintenanceLogs",
            CreateLogDto(device1.Id, "Jordan Lee", "Inspection B."));

        var response3 = await client.PostAsJsonAsync(
            "api/MaintenanceLogs",
            CreateLogDto(device2.Id, "Sam Taylor", "Inspection C."));

        Assert.AreEqual(HttpStatusCode.Created, response1.StatusCode);
        Assert.AreEqual(HttpStatusCode.Created, response2.StatusCode);
        Assert.AreEqual(HttpStatusCode.Created, response3.StatusCode);

        var response = await client.GetAsync(
            $"api/MaintenanceLogs/device/{device1.Id}");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var logs = await response.Content
            .ReadFromJsonAsync<List<MaintenanceLogDto>>();

        Assert.IsNotNull(logs);
        Assert.HasCount(2, logs);

        Assert.IsTrue(logs.All(
            log => log.DeviceAssetId == device1.Id));

        Assert.IsTrue(logs.Any(
            log => log.Technician == "Alex Morgan"));

        Assert.IsTrue(logs.Any(
            log => log.Technician == "Jordan Lee"));
    }

    [TestMethod]
    public async Task GetByDeviceId_WithNonexistentDevice_ShouldReturnEmpty()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "api/MaintenanceLogs/device/999999");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var logs = await response.Content
            .ReadFromJsonAsync<List<MaintenanceLogDto>>();

        Assert.IsNotNull(logs);
        Assert.IsEmpty(logs);
    }

    [TestMethod]
    public async Task Create_WithNonexistentDevice_ShouldReturnBadRequest()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "api/MaintenanceLogs",
            CreateLogDto(999999));

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadAsStringAsync();

        StringAssert.Contains(
            error,
            "Device with ID 999999 does not exist.");

        // Verify the invalid record was not saved.
        var logs = await client.GetFromJsonAsync<List<MaintenanceLogDto>>(
            "api/MaintenanceLogs");

        Assert.IsNotNull(logs);
        Assert.IsEmpty(logs);
    }
}