using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.IntegrationTests.Fixtures;

namespace IoTPlatform.IntegrationTests.ApiTests;

[TestClass]
public class TelemetryMetricsApiTests
{
    private static async Task<CustomWebApplicationFactory>
        CreateFactoryAsync()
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

    private static CreateTelemetryMetricDto CreateMetricDto(
        int deviceAssetId,
        double value = 45.7)
    {
        return new CreateTelemetryMetricDto
        {
            DeviceAssetId = deviceAssetId,
            MetricName = "Pressure",
            Value = value,
            Timestamp = new DateTime(2026, 12, 15, 20, 0, 0)
        };
    }

    [TestMethod]
    public async Task GetAll_WhenDatabaseIsEmpty_ShouldReturnOk()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("api/TelemetryMetrics");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var metrics = await response.Content
            .ReadFromJsonAsync<List<TelemetryMetricDto>>();

        Assert.IsNotNull(metrics);
        Assert.IsEmpty(metrics);
    }

    [TestMethod]
    public async Task Create_WithValidDevice_ShouldReturnCreated()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var response = await client.PostAsJsonAsync(
            "api/TelemetryMetrics",
            CreateMetricDto(device.Id));

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var metric = await response.Content
            .ReadFromJsonAsync<TelemetryMetricDto>();

        Assert.IsNotNull(metric);
        Assert.IsTrue(metric.Id > 0);
        Assert.AreEqual(device.Id, metric.DeviceAssetId);
        Assert.AreEqual("Pressure", metric.MetricName);
        Assert.AreEqual(45.7, metric.Value);
    }

    [TestMethod]
    public async Task GetById_WithExistingMetric_ShouldReturnOk()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var createResponse = await client.PostAsJsonAsync(
            "api/TelemetryMetrics",
            CreateMetricDto(device.Id));

        Assert.AreEqual(HttpStatusCode.Created, createResponse.StatusCode);

        var createdMetric = await createResponse.Content
            .ReadFromJsonAsync<TelemetryMetricDto>();

        Assert.IsNotNull(createdMetric);

        var response = await client.GetAsync(
            $"api/TelemetryMetrics/{createdMetric.Id}");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var metric = await response.Content
            .ReadFromJsonAsync<TelemetryMetricDto>();

        Assert.IsNotNull(metric);
        Assert.AreEqual(createdMetric.Id, metric.Id);
        Assert.AreEqual(device.Id, metric.DeviceAssetId);
        Assert.AreEqual(45.7, metric.Value);
    }

    [TestMethod]
    public async Task GetByDeviceId_ShouldReturnOnlyMatchingMetrics()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device1 = await CreateDeviceAsync(client, "DEV-11111");
        var device2 = await CreateDeviceAsync(client, "DEV-22222");

        var response1 = await client.PostAsJsonAsync(
            "api/TelemetryMetrics",
            CreateMetricDto(device1.Id, 45.7));

        var response2 = await client.PostAsJsonAsync(
            "api/TelemetryMetrics",
            CreateMetricDto(device1.Id, 46.2));

        var response3 = await client.PostAsJsonAsync(
            "api/TelemetryMetrics",
            CreateMetricDto(device2.Id, 25.5));

        Assert.AreEqual(HttpStatusCode.Created, response1.StatusCode);
        Assert.AreEqual(HttpStatusCode.Created, response2.StatusCode);
        Assert.AreEqual(HttpStatusCode.Created, response3.StatusCode);

        var response = await client.GetAsync(
            $"api/TelemetryMetrics/device/{device1.Id}");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var metrics = await response.Content
            .ReadFromJsonAsync<List<TelemetryMetricDto>>();

        Assert.IsNotNull(metrics);
        Assert.HasCount(2, metrics);

        Assert.IsTrue(metrics.All(
            metric => metric.DeviceAssetId == device1.Id));
    }

    [TestMethod]
    public async Task Create_WithNonexistentDevice_ShouldReturnBadRequest()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "api/TelemetryMetrics",
            CreateMetricDto(999999));

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadAsStringAsync();

        StringAssert.Contains(
            error,
            "Device with ID 999999 does not exist.");

        // Verify that no telemetry record was created.
        var metrics = await client.GetFromJsonAsync<List<TelemetryMetricDto>>(
            "api/TelemetryMetrics");

        Assert.IsNotNull(metrics);
        Assert.IsEmpty(metrics);
    }
}