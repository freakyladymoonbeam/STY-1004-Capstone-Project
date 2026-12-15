using IoTPlatform.Domain.Enums;

namespace IoTPlatform.Web.Models;

public class UpdateDeviceStatusViewModel
{
    public int Id { get; set; }

    public DeviceStatus Status { get; set; }
}