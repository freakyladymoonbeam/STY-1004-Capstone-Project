namespace IoTPlatform.Application.DTOs;

public class AlertRuleDto
{
    public int Id { get; set; }

    public int DeviceAssetId { get; set; }

    public string RuleName { get; set; } = string.Empty;

    public double MinValue { get; set; }

    public double MaxValue { get; set; }
}