namespace Unova.Contracts.DTOs.Read;

public class InventoryReadDto : UnovaDTO
{
    public int Total { get; set; }

    public int Active { get; set; }

    public int Inactive { get; set; }

    public int AvailableCopies { get; set; }

    public int ReservedCopies { get; set; }

    public string? Observations { get; set; }

    public int BookID { get; set; }

    public string? BookTitle { get; set; }

    public int UserID { get; set; }

    public string? UserName { get; set; }
}
