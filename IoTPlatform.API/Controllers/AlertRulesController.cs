using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Application.Services;
using IoTPlatform.Domain.Exceptions;

namespace IoTPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlertRulesController : ControllerBase
{
    private readonly IAlertRuleService _service;

    public AlertRulesController(IAlertRuleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rules = await _service.GetAllAlertRulesAsync();

        return Ok(rules);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var rule = await _service.GetAlertRuleByIdAsync(id);

        if (rule == null)
        {
            return NotFound();
        }

        return Ok(rule);
    }

    [HttpGet("device/{deviceAssetId}")]
    public async Task<IActionResult> GetByDeviceId(int deviceAssetId)
    {
        var rules = await _service.GetAlertRulesByDeviceIdAsync(
            deviceAssetId);

        return Ok(rules);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateAlertRuleDto dto)
    {
        try
        {
            var rule = await _service.CreateAlertRuleAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = rule.Id },
                rule);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}