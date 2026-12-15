namespace IoTPlatform.Application.DTOs;

public class CreateAlertRuleDto
{
    public int DeviceAssetId { get; set; }

    public string RuleName { get; set; } = string.Empty;

    public double MinValue { get; set; }

    public double MaxValue { get; set; }
}