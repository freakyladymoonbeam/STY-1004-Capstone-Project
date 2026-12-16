namespace IoTPlatform.Infrastructure.SeedData.Models;

public class AlertRuleSeedModel
{
    public string DeviceSerialNumber { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public double MinValue { get; set; }
    public double MaxValue { get; set; }
}