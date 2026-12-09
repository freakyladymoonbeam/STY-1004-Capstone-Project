using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Application.Interfaces;

public interface IDeviceAssetRepository
    : IRepository<DeviceAsset>
{
    Task<DeviceAsset?> GetBySerialNumberAsync(
        string serialNumber);
}