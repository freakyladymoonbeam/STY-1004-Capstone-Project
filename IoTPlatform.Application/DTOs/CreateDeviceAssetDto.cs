namespace IoTPlatform.Application.DTOs;

public class CreateDeviceAssetDto
{
    public string SerialNumber { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public DateTime InstalledDate { get; set; }
}