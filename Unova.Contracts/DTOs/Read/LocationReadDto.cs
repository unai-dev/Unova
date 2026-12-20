namespace Unova.Contracts.DTOs.Read;

public class LocationReadDto : UnovaDTO
{
    public required string Code { get; set; }

    public required string Aisle { get; set; }

    public required string Shelf { get; set; }

    public required string Column { get; set; }

    public int Limit { get; set; }

    public string Location => $"{Aisle}-{Column}-{Shelf}";

    public int CopiesCount { get; set; }
}
