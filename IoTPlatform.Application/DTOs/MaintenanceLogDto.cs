namespace IoTPlatform.Application.DTOs;

public class MaintenanceLogDto
{
    public int Id { get; set; }

    public int DeviceAssetId { get; set; }

    public DateTime MaintenanceDate { get; set; }

    public string Technician { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;
}