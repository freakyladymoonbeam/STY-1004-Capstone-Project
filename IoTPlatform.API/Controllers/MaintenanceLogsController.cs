using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Application.Services;

namespace IoTPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaintenanceLogsController : ControllerBase
{
    private readonly IMaintenanceLogService _service;

    public MaintenanceLogsController(IMaintenanceLogService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var logs = await _service.GetAllMaintenanceLogsAsync();

        return Ok(logs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var log = await _service.GetMaintenanceLogByIdAsync(id);

        if (log == null)
        {
            return NotFound();
        }

        return Ok(log);
    }

    [HttpGet("device/{deviceAssetId}")]
    public async Task<IActionResult> GetByDeviceId(int deviceAssetId)
    {
        var logs = await _service.GetMaintenanceLogsByDeviceIdAsync(
            deviceAssetId);

        return Ok(logs);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateMaintenanceLogDto dto)
    {
        try
        {
            var log = await _service.CreateMaintenanceLogAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = log.Id },
                log);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}