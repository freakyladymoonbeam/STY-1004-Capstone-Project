using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeviceAssetsController : ControllerBase
{
    private readonly IDeviceAssetRepository _repository;

    public DeviceAssetsController(
        IDeviceAssetRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var devices = await _repository.GetAllAsync();

        return Ok(devices);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var device = await _repository.GetByIdAsync(id);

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
            var device = new DeviceAsset(
                dto.SerialNumber,
                dto.Name,
                dto.InstalledDate);

            await _repository.AddAsync(device);

            return CreatedAtAction(
                nameof(GetById),
                new { id = device.Id },
                device);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}