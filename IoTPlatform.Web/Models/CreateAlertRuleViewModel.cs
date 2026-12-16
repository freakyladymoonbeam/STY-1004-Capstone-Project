using System.ComponentModel.DataAnnotations;

namespace IoTPlatform.Web.Models;

public class CreateAlertRuleViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid device ID.")]
    public int DeviceAssetId { get; set; }

    [Required(ErrorMessage = "Rule name is required.")]
    public string RuleName { get; set; } = string.Empty;

    public double MinValue { get; set; }

    public double MaxValue { get; set; }
}