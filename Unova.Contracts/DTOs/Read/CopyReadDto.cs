namespace Unova.Contracts.DTOs.Read;

public class CopyReadDto : UnovaDTO
{
    public required string Code { get; set; }

    public int BookID { get; set; }

    public string? BookTitle { get; set; }

    public int LocationID { get; set; }

    public string? LocationCode { get; set; }

    //Pasillo-Columna-Estanteria
    public string? LocationName { get; set; }

    public bool IsReserved { get; set; }

    public bool IsAvailable => IsActive && !IsReserved;
}
