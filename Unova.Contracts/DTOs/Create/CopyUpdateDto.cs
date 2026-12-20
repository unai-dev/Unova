namespace Unova.Contracts.DTOs.Create;

public class CopyUpdateDto : CopyCreateDto
{
    public bool IsActive { get; set; } = true;
}
