namespace Unova.App.DTOs.Detail;

public class InventoryDetailDto : InventoryReadDto
{
    public int UserID { get; set; }
    public UserReadDto? User { get; set; }

    public int BookID { get; set; }
    public BookReadDto? Book { get; set; }
}
