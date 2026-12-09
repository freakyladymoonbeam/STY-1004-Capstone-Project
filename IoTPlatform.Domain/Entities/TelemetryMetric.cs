namespace IoTPlatform.Domain.Entities;

public class TelemetryMetric
{
    public int Id { get; private set; }

    public int DeviceAssetId { get; private set; }

    public string MetricName { get; private set; }

    public double Value { get; private set; }

    public DateTime Timestamp { get; private set; }

    public TelemetryMetric(
        int deviceAssetId,
        string metricName,
        double value,
        DateTime timestamp)
    {
        DeviceAssetId = deviceAssetId;
        MetricName = metricName;
        Value = value;
        Timestamp = timestamp;
    }
}