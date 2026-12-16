namespace IoTPlatform.Infrastructure.SeedData.Models;

public class TelemetrySeedModel
{
    public string DeviceSerialNumber { get; set; } = string.Empty;
    public string MetricName { get; set; } = string.Empty;
    public double Value { get; set; }
    public DateTime Timestamp { get; set; }
}