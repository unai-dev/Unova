namespace Unova.Contracts.DTOs.Create;

public class InventoryCreateDto
{
    [StringLength(2000, ErrorMessage = "Máximo {1} caracteres")]
    public string? Observations { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una opción")]
    public int BookID { get; set; }
}
