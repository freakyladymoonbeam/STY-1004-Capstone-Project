using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Application.Interfaces;

public interface ITelemetryMetricRepository
    : IRepository<TelemetryMetric>
{
    Task<IEnumerable<TelemetryMetric>> GetByDeviceAssetIdAsync(
        int deviceAssetId);
}