using APBD_TASK_7.DTOs;
using APBD_TASK_7.Exceptions;
using APBD_TASK_7.Models;
using APBD_TASK_7.Repositories;

namespace APBD_TASK_7.Services;

public class PcService : IPcService
{
    private readonly IPcRepository _repository;

    public PcService(IPcRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PcGetAllDto>> GetAllAsync()
    {
        var pcs = await _repository.GetAllAsync();
        return pcs.Select(p => new PcGetAllDto
        {
            Id = p.Id,
            Name = p.Name,
            Weight = p.Weight,
            Warranty = p.Warranty,
            CreatedAt = p.CreatedAt,
            Stock = p.Stock
        });
    }

    public async Task<PcGetComponentsDto> GetComponentsByIdAsync(int id)
    {
        var pc = await _repository.GetByIdWithComponentsAsync(id);
        if (pc == null)
            throw new NotFoundException($"PC with id {id} not found.");

        return new PcGetComponentsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Components = pc.PCComponents.Select(pc => new ComponentInPcDto
            {
                Code = pc.ComponentCode.Trim(),
                Name = pc.Component.Name,
                Description = pc.Component.Description,
                ManufacturerName = pc.Component.ComponentManufacturer.FullName,
                ComponentTypeName = pc.Component.ComponentType.Name,
                Amount = pc.Amount
            })
        };
    }

    public async Task<PcGetAllDto> CreateAsync(PcCreateDto dto)
    {
        var pc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        var created = await _repository.CreateAsync(pc);

        return new PcGetAllDto
        {
            Id = created.Id,
            Name = created.Name,
            Weight = created.Weight,
            Warranty = created.Warranty,
            CreatedAt = created.CreatedAt,
            Stock = created.Stock
        };
    }

    public async Task UpdateAsync(int id, PcUpdateDto dto)
    {
        var pc = await _repository.GetByIdWithComponentsAsync(id);
        if (pc == null)
            throw new NotFoundException($"PC with id {id} not found.");

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _repository.UpdateAsync(pc);
    }

    public async Task DeleteAsync(int id)
    {
        var pc = await _repository.GetByIdWithComponentsAsync(id);
        if (pc == null)
            throw new NotFoundException($"PC with id {id} not found.");

        await _repository.DeleteAsync(pc);
    }
}
