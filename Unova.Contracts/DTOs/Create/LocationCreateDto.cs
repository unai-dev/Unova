namespace Unova.Contracts.DTOs.Create;

public class LocationCreateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(55, ErrorMessage = "Máximo {1} caracteres")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(5, ErrorMessage = "Máximo {1} caracteres")]
    public string Aisle { get; set; } = string.Empty;
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(5, ErrorMessage = "Máximo {1} caracteres")]
    public string Shelf { get; set; } = string.Empty;
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(5, ErrorMessage = "Máximo {1} caracteres")]
    public string Column { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "Debe ser mayor que cero")]
    public int Limit { get; set; }
}
