namespace Unova.Contracts.DTOs.Common;

public abstract class UnovaDTO
{
    public int ID { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
