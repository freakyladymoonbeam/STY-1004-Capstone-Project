using System.ComponentModel.DataAnnotations;

namespace IoTPlatform.Web.Models;

public class CreateTelemetryMetricViewModel
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid device ID.")]
    public int DeviceAssetId { get; set; }

    [Required(ErrorMessage = "Metric name is required.")]
    public string MetricName { get; set; } = string.Empty;

    [Required]
    public double Value { get; set; }

    [Required]
    public DateTime Timestamp { get; set; } = DateTime.Now;
}