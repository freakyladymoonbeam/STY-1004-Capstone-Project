using IoTPlatform.Application.DTOs;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Application.Services;

public class TelemetryMetricService : ITelemetryMetricService
{
    private readonly ITelemetryMetricRepository _repository;

    private readonly IDeviceAssetRepository _deviceRepository;

    public TelemetryMetricService(
        ITelemetryMetricRepository repository,
        IDeviceAssetRepository deviceRepository)
    {
        _repository = repository;
        _deviceRepository = deviceRepository;
    }

    public async Task<IEnumerable<TelemetryMetricDto>> GetAllTelemetryMetricsAsync()
    {
        var metrics = await _repository.GetAllAsync();

        return metrics.Select(MapToDto).ToList();
    }

    public async Task<TelemetryMetricDto?> GetTelemetryMetricByIdAsync(int id)
    {
        var metric = await _repository.GetByIdAsync(id);

        return metric == null ? null : MapToDto(metric);
    }

    public async Task<IEnumerable<TelemetryMetricDto>> GetTelemetryMetricsByDeviceIdAsync(
        int deviceAssetId)
    {
        var metrics = await _repository.GetByDeviceAssetIdAsync(deviceAssetId);

        return metrics.Select(MapToDto).ToList();
    }

    public async Task<TelemetryMetricDto> CreateTelemetryMetricAsync(
        CreateTelemetryMetricDto dto)
    {
        var device = await _deviceRepository.GetByIdAsync(dto.DeviceAssetId);

        if (device == null)
        {
            throw new ArgumentException(
                $"Device with ID {dto.DeviceAssetId} does not exist.");
        }

        var metric = new TelemetryMetric(
            dto.DeviceAssetId,
            dto.MetricName,
            dto.Value,
            dto.Timestamp);

        await _repository.AddAsync(metric);

        return MapToDto(metric);
    }

    private static TelemetryMetricDto MapToDto(TelemetryMetric metric)
    {
        return new TelemetryMetricDto
        {
            Id = metric.Id,
            DeviceAssetId = metric.DeviceAssetId,
            MetricName = metric.MetricName,
            Value = metric.Value,
            Timestamp = metric.Timestamp
        };
    }
}