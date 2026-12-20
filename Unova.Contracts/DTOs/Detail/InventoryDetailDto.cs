namespace Unova.Contracts.DTOs.Detail;

public class InventoryDetailDto : InventoryReadDto
{
    public UserReadDto? User { get; set; }

    public BookReadDto? Book { get; set; }
}
