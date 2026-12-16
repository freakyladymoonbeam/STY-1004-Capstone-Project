namespace IoTPlatform.Infrastructure.SeedData.Models;

public class MaintenanceLogSeedModel
{
    public string DeviceSerialNumber { get; set; } = string.Empty;
    public DateTime MaintenanceDate { get; set; }
    public string Technician { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}