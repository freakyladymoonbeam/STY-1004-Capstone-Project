using IoTPlatform.Application.DTOs;

namespace IoTPlatform.Application.Services;

public interface IDeviceAssetService
{
    Task<IEnumerable<DeviceAssetDto>> GetAllDeviceAssetsAsync();
    
    Task<DeviceAssetDto?> GetDeviceAssetByIdAsync(Guid id);
}