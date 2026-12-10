namespace IoTPlatform.Web.Models;

public class CreateDeviceAssetViewModel
{
    public string SerialNumber { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public DateTime InstalledDate { get; set; }
}