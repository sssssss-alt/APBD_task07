namespace APBD_TASK_7.DTOs;

public class ComponentInPcDto
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string ManufacturerName { get; set; } = null!;
    public string ComponentTypeName { get; set; } = null!;
    public int Amount { get; set; }
}
