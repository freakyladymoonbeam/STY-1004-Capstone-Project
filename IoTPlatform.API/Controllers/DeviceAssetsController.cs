using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Application.DTOs;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Domain.Exceptions;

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

        var dtos = devices.Select(device => new DeviceAssetDto
        {
            Id = device.Id,
            SerialNumber = device.SerialNumber,
            Name = device.Name,
            Status = device.Status.ToString()
        });

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var device = await _repository.GetByIdAsync(id);

        if (device == null)
        {
            return NotFound();
        }

        var dto = new DeviceAssetDto
        {
            Id = device.Id,
            SerialNumber = device.SerialNumber,
            Name = device.Name,
            Status = device.Status.ToString()
        };

        return Ok(dto);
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

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var device = await _repository.GetByIdAsync(id);

        if (device == null)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(id);

        return NoContent();
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateDeviceStatusDto dto)
    {
        var device = await _repository.GetByIdAsync(id);

        if (device == null)
        {
            return NotFound();
        }

        try
        {
            device.ChangeStatus(dto.Status);

            await _repository.UpdateAsync(device);

            return Ok(device);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}