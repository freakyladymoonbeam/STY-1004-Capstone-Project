using Microsoft.EntityFrameworkCore;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;
using IoTPlatform.Infrastructure.Data;

namespace IoTPlatform.Infrastructure.Repositories;

public class DeviceAssetRepository : IDeviceAssetRepository
{
    private readonly IoTPlatformDbContext _context;

    public DeviceAssetRepository(IoTPlatformDbContext context)
    {
        _context = context;
    }

    public async Task<DeviceAsset?> GetByIdAsync(int id)
    {
        return await _context.DeviceAssets.FindAsync(id);
    }

    public async Task<IEnumerable<DeviceAsset>> GetAllAsync()
    {
        return await _context.DeviceAssets.ToListAsync();
    }

    public async Task AddAsync(DeviceAsset device)
    {
        await _context.DeviceAssets.AddAsync(device);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(DeviceAsset device)
    {
        _context.DeviceAssets.Update(device);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var device = await GetByIdAsync(id);

        if (device != null)
        {
            _context.DeviceAssets.Remove(device);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<DeviceAsset?> GetBySerialNumberAsync(string serialNumber)
    {
        return await _context.DeviceAssets
            .FirstOrDefaultAsync(
                d => d.SerialNumber == serialNumber);
    }
}