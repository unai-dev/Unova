namespace Unova.Contracts.DTOs.Read;

public class BookReadDto : UnovaDTO
{
    public required string Title { get; set; }

    public required string ISBN { get; set; }

    public int Stock { get; set; }

    public string? Synopsis { get; set; }

    public DateTime PublicationAt { get; set; }

    public int AuthorID { get; set; }

    public string? AuthorName { get; set; }

    public int CategoryID { get; set; }

    public string? CategoryName { get; set; }

    public int TotalCopies { get; set; }

    //Ejemplares activos y sin reserva activa
    public int AvailableCopies { get; set; }
}
