using IoTPlatform.Application.DTOs;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Application.Services;

public class AlertRuleService : IAlertRuleService
{
    private readonly IAlertRuleRepository _repository;
    private readonly IDeviceAssetRepository _deviceRepository;

    public AlertRuleService(
        IAlertRuleRepository repository,
        IDeviceAssetRepository deviceRepository)
    {
        _repository = repository;
        _deviceRepository = deviceRepository;
    }

    public async Task<IEnumerable<AlertRuleDto>> GetAllAlertRulesAsync()
    {
        var rules = await _repository.GetAllAsync();

        return rules.Select(MapToDto).ToList();
    }

    public async Task<AlertRuleDto?> GetAlertRuleByIdAsync(int id)
    {
        var rule = await _repository.GetByIdAsync(id);

        return rule == null ? null : MapToDto(rule);
    }

    public async Task<IEnumerable<AlertRuleDto>> GetAlertRulesByDeviceIdAsync(
        int deviceAssetId)
    {
        var rules = await _repository.GetByDeviceAssetIdAsync(deviceAssetId);

        return rules.Select(MapToDto).ToList();
    }

    public async Task<AlertRuleDto> CreateAlertRuleAsync(
        CreateAlertRuleDto dto)
    {
        var device = await _deviceRepository.GetByIdAsync(dto.DeviceAssetId);

        if (device == null)
        {
            throw new ArgumentException(
                $"Device with ID {dto.DeviceAssetId} does not exist.");
        }

        var rule = new AlertRule(
            dto.DeviceAssetId,
            dto.RuleName,
            dto.MinValue,
            dto.MaxValue);

        await _repository.AddAsync(rule);

        return MapToDto(rule);
    }

    private static AlertRuleDto MapToDto(AlertRule rule)
    {
        return new AlertRuleDto
        {
            Id = rule.Id,
            DeviceAssetId = rule.DeviceAssetId,
            RuleName = rule.RuleName,
            MinValue = rule.MinValue,
            MaxValue = rule.MaxValue
        };
    }
}