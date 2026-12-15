using IoTPlatform.Application.DTOs;

namespace IoTPlatform.Application.Services;

public interface IAlertRuleService
{
    Task<IEnumerable<AlertRuleDto>> GetAllAlertRulesAsync();

    Task<AlertRuleDto?> GetAlertRuleByIdAsync(int id);

    Task<IEnumerable<AlertRuleDto>> GetAlertRulesByDeviceIdAsync(
        int deviceAssetId);

    Task<AlertRuleDto> CreateAlertRuleAsync(
        CreateAlertRuleDto dto);
}