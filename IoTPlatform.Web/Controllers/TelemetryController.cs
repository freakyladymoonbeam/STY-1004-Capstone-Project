using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Web.Models;

namespace IoTPlatform.Web.Controllers;

public class TelemetryController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public TelemetryController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client =
            _httpClientFactory.CreateClient("IoTPlatformApi");

        var metrics = await client.GetFromJsonAsync<List<TelemetryMetricDto>>(
            "api/TelemetryMetrics");

        return View(metrics ?? new List<TelemetryMetricDto>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateTelemetryMetricViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateTelemetryMetricViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client =
            _httpClientFactory.CreateClient("IoTPlatformApi");

        var dto = new CreateTelemetryMetricDto
        {
            DeviceAssetId = model.DeviceAssetId,
            MetricName = model.MetricName,
            Value = model.Value,
            Timestamp = model.Timestamp
        };

        var response = await client.PostAsJsonAsync(
            "api/TelemetryMetrics",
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
                ? "Failed to create telemetry measurement."
                : errorMessage);

        return View(model);
    }
}