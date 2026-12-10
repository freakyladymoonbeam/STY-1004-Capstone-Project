namespace IoTPlatform.Web.Models;

public class DeviceAssetViewModel
{
    public int Id { get; set; }

    public string SerialNumber { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
}