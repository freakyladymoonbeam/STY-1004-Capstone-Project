using IoTPlatform.Application.DTOs;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Application.Services;

public class DeviceAssetService : IDeviceAssetService
{
    private readonly IDeviceAssetRepository _repository;

    public DeviceAssetService(IDeviceAssetRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DeviceAssetDto>> GetAllDeviceAssetsAsync()
    {
        var devices = await _repository.GetAllAsync();

        return devices.Select(MapToDto).ToList();
    }

    public async Task<DeviceAssetDto?> GetDeviceAssetByIdAsync(int id)
    {
        var device = await _repository.GetByIdAsync(id);

        return device == null ? null : MapToDto(device);
    }

    public async Task<DeviceAssetDto> CreateDeviceAssetAsync(
        CreateDeviceAssetDto dto)
    {
        var device = new DeviceAsset(
            dto.SerialNumber,
            dto.Name,
            dto.InstalledDate);

        await _repository.AddAsync(device);

        return MapToDto(device);
    }

    public async Task<DeviceAssetDto?> UpdateDeviceStatusAsync(
        int id,
        UpdateDeviceStatusDto dto)
    {
        var device = await _repository.GetByIdAsync(id);

        if (device == null)
        {
            return null;
        }

        device.ChangeStatus(dto.Status);

        await _repository.UpdateAsync(device);

        return MapToDto(device);
    }

    public async Task<bool> DeleteDeviceAssetAsync(int id)
    {
        var device = await _repository.GetByIdAsync(id);

        if (device == null)
        {
            return false;
        }

        await _repository.DeleteAsync(id);

        return true;
    }

    private static DeviceAssetDto MapToDto(DeviceAsset device)
    {
        return new DeviceAssetDto
        {
            Id = device.Id,
            SerialNumber = device.SerialNumber,
            Name = device.Name,
            Status = device.Status.ToString()
        };
    }
}