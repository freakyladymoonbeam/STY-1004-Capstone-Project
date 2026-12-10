using IoTPlatform.Domain.Enums;

namespace IoTPlatform.Application.DTOs;

public class UpdateDeviceStatusDto
{
    public DeviceStatus Status { get; set; }
}