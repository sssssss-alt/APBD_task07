using APBD_TASK_7.DTOs;

namespace APBD_TASK_7.Services;

public interface IPcService
{
    Task<IEnumerable<PcGetAllDto>> GetAllAsync();
    Task<PcGetComponentsDto> GetComponentsByIdAsync(int id);
    Task<PcGetAllDto> CreateAsync(PcCreateDto dto);
    Task UpdateAsync(int id, PcUpdateDto dto);
    Task DeleteAsync(int id);
}
