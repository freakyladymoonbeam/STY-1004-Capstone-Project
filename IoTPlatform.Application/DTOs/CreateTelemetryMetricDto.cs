namespace IoTPlatform.Application.DTOs;

public class CreateTelemetryMetricDto
{
    public int DeviceAssetId { get; set; }

    public string MetricName { get; set; } = string.Empty;

    public double Value { get; set; }

    public DateTime Timestamp { get; set; }
}