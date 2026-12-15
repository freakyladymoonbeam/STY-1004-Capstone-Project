namespace IoTPlatform.Application.DTOs;

public class CreateMaintenanceLogDto
{
    public int DeviceAssetId { get; set; }

    public DateTime MaintenanceDate { get; set; }

    public string Technician { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;
}