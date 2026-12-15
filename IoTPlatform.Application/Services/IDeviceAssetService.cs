using IoTPlatform.Application.DTOs;

namespace IoTPlatform.Application.Services;

public interface IDeviceAssetService
{
    Task<IEnumerable<DeviceAssetDto>> GetAllDeviceAssetsAsync();

    Task<DeviceAssetDto?> GetDeviceAssetByIdAsync(int id);

    Task<DeviceAssetDto> CreateDeviceAssetAsync(
        CreateDeviceAssetDto dto);

    Task<DeviceAssetDto?> UpdateDeviceStatusAsync(
        int id,
        UpdateDeviceStatusDto dto);

    Task<bool> DeleteDeviceAssetAsync(int id);
}