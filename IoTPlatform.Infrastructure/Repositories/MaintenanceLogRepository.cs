using Microsoft.EntityFrameworkCore;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Infrastructure.Data;

namespace IoTPlatform.Infrastructure.Repositories;

public class MaintenanceLogRepository : IMaintenanceLogRepository
{
    private readonly IoTPlatformDbContext _context;

    public MaintenanceLogRepository(IoTPlatformDbContext context)
    {
        _context = context;
    }

    public async Task<MaintenanceLog?> GetByIdAsync(int id)
    {
        return await _context.MaintenanceLogs.FindAsync(id);
    }

    public async Task<IEnumerable<MaintenanceLog>> GetAllAsync()
    {
        return await _context.MaintenanceLogs.ToListAsync();
    }

    public async Task<IEnumerable<MaintenanceLog>> GetByDeviceAssetIdAsync(
        int deviceAssetId)
    {
        return await _context.MaintenanceLogs
            .Where(log => log.DeviceAssetId == deviceAssetId)
            .ToListAsync();
    }

    public async Task AddAsync(MaintenanceLog log)
    {
        await _context.MaintenanceLogs.AddAsync(log);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(MaintenanceLog log)
    {
        _context.MaintenanceLogs.Update(log);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var log = await GetByIdAsync(id);

        if (log != null)
        {
            _context.MaintenanceLogs.Remove(log);
            await _context.SaveChangesAsync();
        }
    }
}