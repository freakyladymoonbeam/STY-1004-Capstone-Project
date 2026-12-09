using IoTPlatform.Domain.Exceptions;

namespace IoTPlatform.Domain.Entities;

public class AlertRule
{
    public int Id { get; private set; }

    public int DeviceAssetId { get; private set; }

    public string RuleName { get; private set; }

    public double MinValue { get; private set; }

    public double MaxValue { get; private set; }

    public AlertRule(
        int deviceAssetId,
        string ruleName,
        double minValue,
        double maxValue)
    {
        if (minValue <= 0)
        {
            throw new DomainException(
                "Minimum value must be greater than zero.");
        }

        if (maxValue <= 0)
        {
            throw new DomainException(
                "Maximum value must be greater than zero.");
        }

        if (minValue >= maxValue)
        {
            throw new DomainException(
                "Minimum value must be less than maximum value.");
        }

        DeviceAssetId = deviceAssetId;
        RuleName = ruleName;
        MinValue = minValue;
        MaxValue = maxValue;
    }
}