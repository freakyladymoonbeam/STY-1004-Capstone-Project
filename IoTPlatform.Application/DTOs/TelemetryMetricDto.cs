namespace IoTPlatform.Application.DTOs;

public class TelemetryMetricDto
{
    public int Id { get; set; }

    public int DeviceAssetId { get; set; }

    public string MetricName { get; set; } = string.Empty;

    public double Value { get; set; }

    public DateTime Timestamp { get; set; }
}