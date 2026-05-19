namespace APBD_TASK_7.DTOs;

public class PcGetComponentsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public IEnumerable<ComponentInPcDto> Components { get; set; } = new List<ComponentInPcDto>();
}
