using APBD_TASK_7.Data;
using APBD_TASK_7.Models;
using Microsoft.EntityFrameworkCore;

namespace APBD_TASK_7.Repositories;

public class PcRepository : IPcRepository
{
    private readonly AppDbContext _context;

    public PcRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PC>> GetAllAsync()
    {
        return await _context.PCs.ToListAsync();
    }

    public async Task<PC?> GetByIdWithComponentsAsync(int id)
    {
        return await _context.PCs
            .Include(p => p.PCComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.ComponentManufacturer)
            .Include(p => p.PCComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<PC> CreateAsync(PC pc)
    {
        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();
        return pc;
    }

    public async Task UpdateAsync(PC pc)
    {
        _context.PCs.Update(pc);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(PC pc)
    {
        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.PCs.AnyAsync(p => p.Id == id);
    }
}
