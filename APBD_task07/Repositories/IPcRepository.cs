using APBD_TASK_7.Models;

namespace APBD_TASK_7.Repositories;

public interface IPcRepository
{
    Task<IEnumerable<PC>> GetAllAsync();
    Task<PC?> GetByIdWithComponentsAsync(int id);
    Task<PC> CreateAsync(PC pc);
    Task UpdateAsync(PC pc);
    Task DeleteAsync(PC pc);
    Task<bool> ExistsAsync(int id);
}
