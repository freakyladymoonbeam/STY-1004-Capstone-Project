using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Web.Models;

namespace IoTPlatform.Web.Controllers;

public class DevicesController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DevicesController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client =
            _httpClientFactory.CreateClient("IoTPlatformApi");

        var response =
            await client.GetAsync("api/DeviceAssets");

        response.EnsureSuccessStatusCode();

        var json =
            await response.Content.ReadAsStringAsync();

        var deviceDtos =
            JsonSerializer.Deserialize<List<DeviceAssetDto>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })
            ?? new List<DeviceAssetDto>();

        var devices = deviceDtos.Select(device =>
            new DeviceAssetViewModel
            {
                Id = device.Id,
                SerialNumber = device.SerialNumber,
                Name = device.Name,
                Status = device.Status.ToString()
            })
            .ToList();

        return View(devices);
    }
}