namespace IoTPlatform.Domain.Entities;

public class MaintenanceLog
{
    public int Id { get; private set; }

    public int DeviceAssetId { get; private set; }

    public DateTime MaintenanceDate { get; private set; }

    public string Technician { get; private set; }

    public string Notes { get; private set; }

    public MaintenanceLog(
        int deviceAssetId,
        DateTime maintenanceDate,
        string technician,
        string notes)
    {
        DeviceAssetId = deviceAssetId;
        MaintenanceDate = maintenanceDate;
        Technician = technician;
        Notes = notes;
    }
}