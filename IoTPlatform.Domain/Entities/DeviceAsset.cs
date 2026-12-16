using System.Collections.Generic;
using IoTPlatform.Domain.Enums;
using IoTPlatform.Domain.Exceptions;
using IoTPlatform.Domain.ValueObjects;

namespace IoTPlatform.Domain.Entities;

public class DeviceAsset
{
    public int Id { get; private set; }

    public string SerialNumber { get; private set; }

    public string Name { get; private set; }

    public DeviceStatus Status { get; private set; }

    public DateTime InstalledDate { get; private set; }

    public ICollection<TelemetryMetric> TelemetryMetrics { get; private set; }
        = new List<TelemetryMetric>();

    public ICollection<AlertRule> AlertRules { get; private set; }
        = new List<AlertRule>();

    public ICollection<MaintenanceLog> MaintenanceLogs { get; private set; }
        = new List<MaintenanceLog>();

    public DeviceAsset(
        string serialNumber,
        string name,
        DateTime installedDate)
    {
        SerialNumber = new SerialNumber(serialNumber).Value;
        Name = name;
        InstalledDate = installedDate;
        Status = DeviceStatus.Registered;
    }

    public void ChangeStatus(DeviceStatus newStatus)
    {
        bool validTransition =
            (Status == DeviceStatus.Registered &&
             newStatus == DeviceStatus.Active)

            ||

            (Status == DeviceStatus.Active &&
             (newStatus == DeviceStatus.Maintenance ||
              newStatus == DeviceStatus.Retired))

            ||

            (Status == DeviceStatus.Maintenance &&
             (newStatus == DeviceStatus.Active ||
              newStatus == DeviceStatus.Retired));

        if (!validTransition)
        {
            throw new DomainException(
                $"Invalid status transition from {Status} to {newStatus}.");
        }

        Status = newStatus;
    }
}