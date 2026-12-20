namespace Unova.Contracts.DTOs.Create;

public class BookingCreateDto
{
    public DateTime? StartTime { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una opción")]
    public int CopyID { get; set; }
}
