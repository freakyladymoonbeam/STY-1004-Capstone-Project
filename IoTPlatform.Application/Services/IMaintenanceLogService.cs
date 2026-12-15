using IoTPlatform.Application.DTOs;

namespace IoTPlatform.Application.Services;

public interface IMaintenanceLogService
{
    Task<IEnumerable<MaintenanceLogDto>> GetAllMaintenanceLogsAsync();

    Task<MaintenanceLogDto?> GetMaintenanceLogByIdAsync(int id);

    Task<IEnumerable<MaintenanceLogDto>> GetMaintenanceLogsByDeviceIdAsync(
        int deviceAssetId);

    Task<MaintenanceLogDto> CreateMaintenanceLogAsync(
        CreateMaintenanceLogDto dto);
}