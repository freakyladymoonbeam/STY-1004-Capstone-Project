using IoTPlatform.Application.DTOs;

namespace IoTPlatform.Application.Services;

public interface ITelemetryMetricService
{
    Task<IEnumerable<TelemetryMetricDto>> GetAllTelemetryMetricsAsync();

    Task<TelemetryMetricDto?> GetTelemetryMetricByIdAsync(int id);

    Task<IEnumerable<TelemetryMetricDto>> GetTelemetryMetricsByDeviceIdAsync(
        int deviceAssetId);

    Task<TelemetryMetricDto> CreateTelemetryMetricAsync(
        CreateTelemetryMetricDto dto);
}