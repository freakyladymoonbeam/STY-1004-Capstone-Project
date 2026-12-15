using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Application.Interfaces;

public interface IMaintenanceLogRepository
    : IRepository<MaintenanceLog>
{
    Task<IEnumerable<MaintenanceLog>> GetByDeviceAssetIdAsync(
        int deviceAssetId);
}