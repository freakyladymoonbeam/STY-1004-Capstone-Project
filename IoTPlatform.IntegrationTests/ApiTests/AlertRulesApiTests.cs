using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Infrastructure.Data;
using IoTPlatform.IntegrationTests.Fixtures;

namespace IoTPlatform.IntegrationTests.ApiTests;

[TestClass]
public class AlertRulesApiTests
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

        var device = await response.Content.ReadFromJsonAsync<DeviceAssetDto>();

        Assert.IsNotNull(device);

        return device;
    }

    private static CreateAlertRuleDto CreateRuleDto(
        int deviceAssetId,
        double minValue = 10,
        double maxValue = 100)
    {
        return new CreateAlertRuleDto
        {
            DeviceAssetId = deviceAssetId,
            RuleName = "Pressure Operating Limits",
            MinValue = minValue,
            MaxValue = maxValue
        };
    }

    [TestMethod]
    public async Task GetAll_WhenDatabaseIsEmpty_ShouldReturnOk()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("api/AlertRules");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var rules = await response.Content.ReadFromJsonAsync<List<AlertRuleDto>>();

        Assert.IsNotNull(rules);
        Assert.IsEmpty(rules);
    }

    [TestMethod]
    public async Task Create_WithValidRule_ShouldReturnCreated()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var response = await client.PostAsJsonAsync(
            "api/AlertRules",
            CreateRuleDto(device.Id));

        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var rule = await response.Content.ReadFromJsonAsync<AlertRuleDto>();

        Assert.IsNotNull(rule);
        Assert.IsTrue(rule.Id > 0);
        Assert.AreEqual(device.Id, rule.DeviceAssetId);
        Assert.AreEqual("Pressure Operating Limits", rule.RuleName);
        Assert.AreEqual(10.0, rule.MinValue);
        Assert.AreEqual(100.0, rule.MaxValue);
    }

    [TestMethod]
    public async Task GetById_WithExistingRule_ShouldReturnOk()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var createResponse = await client.PostAsJsonAsync(
            "api/AlertRules",
            CreateRuleDto(device.Id));

        Assert.AreEqual(HttpStatusCode.Created, createResponse.StatusCode);

        var createdRule = await createResponse.Content
            .ReadFromJsonAsync<AlertRuleDto>();

        Assert.IsNotNull(createdRule);

        var response = await client.GetAsync(
            $"api/AlertRules/{createdRule.Id}");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var rule = await response.Content.ReadFromJsonAsync<AlertRuleDto>();

        Assert.IsNotNull(rule);
        Assert.AreEqual(createdRule.Id, rule.Id);
        Assert.AreEqual(device.Id, rule.DeviceAssetId);
    }

    [TestMethod]
    public async Task GetById_WithNonexistentRule_ShouldReturnNotFound()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("api/AlertRules/999999");

        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [TestMethod]
    public async Task GetByDeviceId_ShouldReturnOnlyMatchingRules()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device1 = await CreateDeviceAsync(client, "DEV-11111");
        var device2 = await CreateDeviceAsync(client, "DEV-22222");

        var response1 = await client.PostAsJsonAsync(
            "api/AlertRules", CreateRuleDto(device1.Id, 10, 100));

        var response2 = await client.PostAsJsonAsync(
            "api/AlertRules", CreateRuleDto(device1.Id, 20, 80));

        var response3 = await client.PostAsJsonAsync(
            "api/AlertRules", CreateRuleDto(device2.Id, 30, 90));

        Assert.AreEqual(HttpStatusCode.Created, response1.StatusCode);
        Assert.AreEqual(HttpStatusCode.Created, response2.StatusCode);
        Assert.AreEqual(HttpStatusCode.Created, response3.StatusCode);

        var response = await client.GetAsync(
            $"api/AlertRules/device/{device1.Id}");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        var rules = await response.Content.ReadFromJsonAsync<List<AlertRuleDto>>();

        Assert.IsNotNull(rules);
        Assert.HasCount(2, rules);
        Assert.IsTrue(rules.All(rule => rule.DeviceAssetId == device1.Id));
    }

    [TestMethod]
    public async Task Create_WithInvalidRange_ShouldReturnBadRequest()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var response = await client.PostAsJsonAsync(
            "api/AlertRules",
            CreateRuleDto(device.Id, 100, 10));

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadAsStringAsync();

        StringAssert.Contains(
            error,
            "Minimum value must be less than maximum value.");

        var rules = await client.GetFromJsonAsync<List<AlertRuleDto>>(
            "api/AlertRules");

        Assert.IsNotNull(rules);
        Assert.IsEmpty(rules);
    }

    [TestMethod]
    public async Task Create_WithZeroMinimum_ShouldReturnBadRequest()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var response = await client.PostAsJsonAsync(
            "api/AlertRules",
            CreateRuleDto(device.Id, 0, 100));

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadAsStringAsync();

        StringAssert.Contains(
            error,
            "Minimum value must be greater than zero.");
    }

    [TestMethod]
    public async Task Create_WithZeroMaximum_ShouldReturnBadRequest()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var device = await CreateDeviceAsync(client);

        var response = await client.PostAsJsonAsync(
            "api/AlertRules",
            CreateRuleDto(device.Id, 10, 0));

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadAsStringAsync();

        StringAssert.Contains(
            error,
            "Maximum value must be greater than zero.");
    }

    [TestMethod]
    public async Task Create_WithNonexistentDevice_ShouldReturnBadRequest()
    {
        using var factory = await CreateFactoryAsync();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "api/AlertRules",
            CreateRuleDto(999999));

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);

        var error = await response.Content.ReadAsStringAsync();

        StringAssert.Contains(
            error,
            "Device with ID 999999 does not exist.");

        var rules = await client.GetFromJsonAsync<List<AlertRuleDto>>(
            "api/AlertRules");

        Assert.IsNotNull(rules);
        Assert.IsEmpty(rules);
    }
}