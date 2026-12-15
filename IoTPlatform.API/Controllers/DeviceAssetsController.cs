using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Application.Services;
using IoTPlatform.Domain.Exceptions;

namespace IoTPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeviceAssetsController : ControllerBase
{
    private readonly IDeviceAssetService _service;

    public DeviceAssetsController(IDeviceAssetService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var devices = await _service.GetAllDeviceAssetsAsync();

        return Ok(devices);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var device = await _service.GetDeviceAssetByIdAsync(id);

        if (device == null)
        {
            return NotFound();
        }

        return Ok(device);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateDeviceAssetDto dto)
    {
        try
        {
            var device = await _service.CreateDeviceAssetAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = device.Id },
                device);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteDeviceAssetAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateDeviceStatusDto dto)
    {
        try
        {
            var device = await _service.UpdateDeviceStatusAsync(id, dto);

            if (device == null)
            {
                return NotFound();
            }

            return Ok(device);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}