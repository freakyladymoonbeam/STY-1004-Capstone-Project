using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Application.Services;

namespace IoTPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TelemetryMetricsController : ControllerBase
{
    private readonly ITelemetryMetricService _service;

    public TelemetryMetricsController(ITelemetryMetricService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var metrics = await _service.GetAllTelemetryMetricsAsync();

        return Ok(metrics);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var metric = await _service.GetTelemetryMetricByIdAsync(id);

        if (metric == null)
        {
            return NotFound();
        }

        return Ok(metric);
    }

    [HttpGet("device/{deviceAssetId}")]
    public async Task<IActionResult> GetByDeviceId(int deviceAssetId)
    {
        var metrics = await _service.GetTelemetryMetricsByDeviceIdAsync(
            deviceAssetId);

        return Ok(metrics);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateTelemetryMetricDto dto)
    {
        try
        {
            var metric = await _service.CreateTelemetryMetricAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = metric.Id },
                metric);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}