using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Application.Interfaces;

public interface IAlertRuleRepository
    : IRepository<AlertRule>
{
    Task<IEnumerable<AlertRule>> GetByDeviceAssetIdAsync(
        int deviceAssetId);
}