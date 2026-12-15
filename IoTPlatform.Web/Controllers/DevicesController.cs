using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Web.Models;
using IoTPlatform.Domain.Enums;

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

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateDeviceAssetViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client =
            _httpClientFactory.CreateClient("IoTPlatformApi");

        var dto = new CreateDeviceAssetDto
        {
            SerialNumber = model.SerialNumber,
            Name = model.Name,
            InstalledDate = model.InstalledDate
        };

        var json = JsonSerializer.Serialize(dto);

        var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");

        var response =
            await client.PostAsync(
                "api/DeviceAssets",
                content);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        var errorMessage =
            await response.Content.ReadAsStringAsync();

        ModelState.AddModelError(
            "",
            errorMessage);
        
        return View(model);
    }

    [HttpGet]
    public IActionResult UpdateStatus(int id)
    {
        var model = new UpdateDeviceStatusViewModel
        {
            Id = id
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(
        UpdateDeviceStatusViewModel model)
    {
        var client =
            _httpClientFactory.CreateClient("IoTPlatformApi");

        var dto = new UpdateDeviceStatusDto
        {
            Status = model.Status
        };

        var json = JsonSerializer.Serialize(dto);

        var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");

        var response =
            await client.PutAsync(
                $"api/DeviceAssets/{model.Id}/status",
                content);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        var errorMessage =
            await response.Content.ReadAsStringAsync();

        ModelState.AddModelError(
            "",
            errorMessage);

        return View(model);
    }
}