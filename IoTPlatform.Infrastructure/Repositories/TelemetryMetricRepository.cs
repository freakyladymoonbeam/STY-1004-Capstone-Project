using Microsoft.EntityFrameworkCore;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Infrastructure.Data;

namespace IoTPlatform.Infrastructure.Repositories;

public class TelemetryMetricRepository : ITelemetryMetricRepository
{
    private readonly IoTPlatformDbContext _context;

    public TelemetryMetricRepository(IoTPlatformDbContext context)
    {
        _context = context;
    }

    public async Task<TelemetryMetric?> GetByIdAsync(int id)
    {
        return await _context.TelemetryMetrics.FindAsync(id);
    }

    public async Task<IEnumerable<TelemetryMetric>> GetAllAsync()
    {
        return await _context.TelemetryMetrics.ToListAsync();
    }

    public async Task<IEnumerable<TelemetryMetric>> GetByDeviceAssetIdAsync(
    int deviceAssetId)
    {
        return await _context.TelemetryMetrics
            .Where(metric => metric.DeviceAssetId == deviceAssetId)
            .ToListAsync();
    }

    public async Task AddAsync(TelemetryMetric metric)
    {
        await _context.TelemetryMetrics.AddAsync(metric);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TelemetryMetric metric)
    {
        _context.TelemetryMetrics.Update(metric);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var metric = await GetByIdAsync(id);

        if (metric != null)
        {
            _context.TelemetryMetrics.Remove(metric);
            await _context.SaveChangesAsync();
        }
    }
}