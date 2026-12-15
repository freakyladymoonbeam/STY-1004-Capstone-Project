using Microsoft.EntityFrameworkCore;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Infrastructure.Data;

namespace IoTPlatform.Infrastructure.Repositories;

public class AlertRuleRepository : IAlertRuleRepository
{
    private readonly IoTPlatformDbContext _context;

    public AlertRuleRepository(IoTPlatformDbContext context)
    {
        _context = context;
    }

    public async Task<AlertRule?> GetByIdAsync(int id)
    {
        return await _context.AlertRules.FindAsync(id);
    }

    public async Task<IEnumerable<AlertRule>> GetAllAsync()
    {
        return await _context.AlertRules.ToListAsync();
    }

    public async Task<IEnumerable<AlertRule>> GetByDeviceAssetIdAsync(
        int deviceAssetId)
    {
        return await _context.AlertRules
            .Where(rule => rule.DeviceAssetId == deviceAssetId)
            .ToListAsync();
    }

    public async Task AddAsync(AlertRule rule)
    {
        await _context.AlertRules.AddAsync(rule);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(AlertRule rule)
    {
        _context.AlertRules.Update(rule);
        await _context.SaveChangesAsync();
    }
    
    public async Task DeleteAsync(int id)
    {
        var rule = await GetByIdAsync(id);

        if (rule != null)
        {
            _context.AlertRules.Remove(rule);
            await _context.SaveChangesAsync();
        }
    }
}