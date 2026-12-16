using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Domain.Enums;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.IntegrationTests.Fixtures;

namespace IoTPlatform.IntegrationTests.ApiTests;

[TestClass]
public class DeviceAssetsApiTests
{
    private static async Task<CustomWebApplicationFactory>
        CreateFactoryAsync()
    {
        var factory = new CustomWebApplicationFactory();

        try
        {
            // Start the test API.
            using var client = factory.CreateClient();

            // Initialize the isolated SQLite database.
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

    private static CreateDeviceAssetDto CreateValidDeviceDto(
        string serialNumber = "DEV-12345")
    {
        return new CreateDeviceAssetDto
        {
            SerialNumber = serialNumber,
            Name = "Test Pressure Sensor",
            InstalledDate = new DateTime(2026, 12, 15)
        };
    }

    private static async Task<DeviceAssetDto> CreateDeviceAsync(
        HttpClient client,
        string serialNumber = "DEV-12345")
    {
        var response = await client.PostAsJsonAsync(
            "api/DeviceAssets",
            CreateValidDeviceDto(serialNumber));

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var device = await response.Content
            .ReadFromJsonAsync<DeviceAssetDto>();

        Assert.IsNotNull(device);

        return device;
    }

    [TestMethod]
    public async Task GetAll_WhenDatabaseIsEmpty_ShouldReturnOk()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("api/DeviceAssets");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var devices = await response.Content
            .ReadFromJsonAsync<List<DeviceAssetDto>>();

        Assert.IsNotNull(devices);
        Assert.IsEmpty(devices);
    }

    [TestMethod]
    public async Task Create_WithValidDevice_ShouldReturnCreated()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "api/DeviceAssets",
            CreateValidDeviceDto());

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var device = await response.Content
            .ReadFromJsonAsync<DeviceAssetDto>();

        Assert.IsNotNull(device);
        Assert.IsTrue(device.Id > 0);
        Assert.AreEqual("DEV-12345", device.SerialNumber);
        Assert.AreEqual("Test Pressure Sensor", device.Name);
        Assert.AreEqual("Registered", device.Status);
    }

    [TestMethod]
    public async Task Create_WithInvalidSerialNumber_ShouldReturnBadRequest()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "api/DeviceAssets",
            CreateValidDeviceDto("INVALID"));

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadAsStringAsync();

        StringAssert.Contains(
            error,
            "Serial number must match format DEV-12345.");

        // Verify the invalid device was not saved.
        var devices = await client.GetFromJsonAsync<List<DeviceAssetDto>>(
            "api/DeviceAssets");

        Assert.IsNotNull(devices);
        Assert.IsEmpty(devices);
    }

    [TestMethod]
    public async Task GetById_WithExistingDevice_ShouldReturnOk()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var createdDevice = await CreateDeviceAsync(client);

        var response = await client.GetAsync(
            $"api/DeviceAssets/{createdDevice.Id}");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var device = await response.Content
            .ReadFromJsonAsync<DeviceAssetDto>();

        Assert.IsNotNull(device);
        Assert.AreEqual(createdDevice.Id, device.Id);
        Assert.AreEqual("DEV-12345", device.SerialNumber);
    }

    [TestMethod]
    public async Task GetById_WithNonexistentDevice_ShouldReturnNotFound()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "api/DeviceAssets/999999");

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public async Task UpdateStatus_WithValidTransition_ShouldReturnOk()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var response = await client.PutAsJsonAsync(
            $"api/DeviceAssets/{device.Id}/status",
            new UpdateDeviceStatusDto
            {
                Status = DeviceStatus.Active
            });

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var updatedDevice = await response.Content
            .ReadFromJsonAsync<DeviceAssetDto>();

        Assert.IsNotNull(updatedDevice);
        Assert.AreEqual("Active", updatedDevice.Status);

        // Verify the change was persisted.
        var savedDevice = await client.GetFromJsonAsync<DeviceAssetDto>(
            $"api/DeviceAssets/{device.Id}");

        Assert.IsNotNull(savedDevice);
        Assert.AreEqual("Active", savedDevice.Status);
    }

    [TestMethod]
    public async Task UpdateStatus_WithInvalidTransition_ShouldReturnBadRequest()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        // Registered -> Retired is not allowed.
        var response = await client.PutAsJsonAsync(
            $"api/DeviceAssets/{device.Id}/status",
            new UpdateDeviceStatusDto
            {
                Status = DeviceStatus.Retired
            });

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadAsStringAsync();

        StringAssert.Contains(
            error,
            "Invalid status transition from Registered to Retired.");

        // Verify the device remains Registered.
        var savedDevice = await client.GetFromJsonAsync<DeviceAssetDto>(
            $"api/DeviceAssets/{device.Id}");

        Assert.IsNotNull(savedDevice);
        Assert.AreEqual("Registered", savedDevice.Status);
    }

    [TestMethod]
    public async Task Delete_WithExistingDevice_ShouldReturnNoContent()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var response = await client.DeleteAsync(
            $"api/DeviceAssets/{device.Id}");

        Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);

        // Verify the deleted device cannot be retrieved.
        var getResponse = await client.GetAsync(
            $"api/DeviceAssets/{device.Id}");

        Assert.AreEqual(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [TestMethod]
    public async Task Delete_WithNonexistentDevice_ShouldReturnNotFound()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.DeleteAsync(
            "api/DeviceAssets/999999");

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
    }
}