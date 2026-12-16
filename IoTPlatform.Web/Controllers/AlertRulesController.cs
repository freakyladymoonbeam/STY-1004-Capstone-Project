using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Web.Models;

namespace IoTPlatform.Web.Controllers;

public class AlertRulesController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AlertRulesController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client =
            _httpClientFactory.CreateClient("IoTPlatformApi");

        var rules = await client.GetFromJsonAsync<List<AlertRuleDto>>(
            "api/AlertRules");

        return View(rules ?? new List<AlertRuleDto>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateAlertRuleViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateAlertRuleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client =
            _httpClientFactory.CreateClient("IoTPlatformApi");

        var dto = new CreateAlertRuleDto
        {
            DeviceAssetId = model.DeviceAssetId,
            RuleName = model.RuleName,
            MinValue = model.MinValue,
            MaxValue = model.MaxValue
        };

        var response = await client.PostAsJsonAsync(
            "api/AlertRules",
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
                ? "Failed to create alert rule."
                : errorMessage);

        return View(model);
    }
}