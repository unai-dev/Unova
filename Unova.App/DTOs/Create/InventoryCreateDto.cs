namespace Unova.App.DTOs.Create;

public class InventoryCreateDto
{
    [StringLength(2000)]
    public string? Observations { get; set; }

    public int BookID { get; set; }
}
