using IoTPlatform.Application.DTOs;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Application.Services;

public class MaintenanceLogService : IMaintenanceLogService
{
    private readonly IMaintenanceLogRepository _repository;
    private readonly IDeviceAssetRepository _deviceRepository;

    public MaintenanceLogService(
        IMaintenanceLogRepository repository,
        IDeviceAssetRepository deviceRepository)
    {
        _repository = repository;
        _deviceRepository = deviceRepository;
    }

    public async Task<IEnumerable<MaintenanceLogDto>> GetAllMaintenanceLogsAsync()
    {
        var logs = await _repository.GetAllAsync();

        return logs.Select(MapToDto).ToList();
    }

    public async Task<MaintenanceLogDto?> GetMaintenanceLogByIdAsync(int id)
    {
        var log = await _repository.GetByIdAsync(id);

        return log == null ? null : MapToDto(log);
    }

    public async Task<IEnumerable<MaintenanceLogDto>> GetMaintenanceLogsByDeviceIdAsync(
        int deviceAssetId)
    {
        var logs = await _repository.GetByDeviceAssetIdAsync(deviceAssetId);

        return logs.Select(MapToDto).ToList();
    }

    public async Task<MaintenanceLogDto> CreateMaintenanceLogAsync(
        CreateMaintenanceLogDto dto)
    {
        var device = await _deviceRepository.GetByIdAsync(dto.DeviceAssetId);

        if (device == null)
        {
            throw new ArgumentException(
                $"Device with ID {dto.DeviceAssetId} does not exist.");
        }

        var log = new MaintenanceLog(
            dto.DeviceAssetId,
            dto.MaintenanceDate,
            dto.Technician,
            dto.Notes);

        await _repository.AddAsync(log);

        return MapToDto(log);
    }

    private static MaintenanceLogDto MapToDto(MaintenanceLog log)
    {
        return new MaintenanceLogDto
        {
            Id = log.Id,
            DeviceAssetId = log.DeviceAssetId,
            MaintenanceDate = log.MaintenanceDate,
            Technician = log.Technician,
            Notes = log.Notes
        };
    }
}