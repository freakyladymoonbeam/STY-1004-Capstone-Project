using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Web.Models;

namespace IoTPlatform.Web.Controllers;

public class MaintenanceLogsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public MaintenanceLogsController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client =
            _httpClientFactory.CreateClient("IoTPlatformApi");

        var logs = await client.GetFromJsonAsync<List<MaintenanceLogDto>>(
            "api/MaintenanceLogs");

        return View(logs ?? new List<MaintenanceLogDto>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateMaintenanceLogViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateMaintenanceLogViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client =
            _httpClientFactory.CreateClient("IoTPlatformApi");

        var dto = new CreateMaintenanceLogDto
        {
            DeviceAssetId = model.DeviceAssetId,
            MaintenanceDate = model.MaintenanceDate,
            Technician = model.Technician,
            Notes = model.Notes
        };

        var response = await client.PostAsJsonAsync(
            "api/MaintenanceLogs",
            dto);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        var errorMessage =
            await response.Content.ReadAsStringAsync();

        ModelState.AddModelError(
            "",
            string.IsNullOrWhiteSpace(errorMessage)
                ? "Failed to create maintenance log."
                : errorMessage);

        return View(model);
    }
}