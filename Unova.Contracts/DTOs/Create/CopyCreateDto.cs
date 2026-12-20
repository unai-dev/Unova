namespace Unova.Contracts.DTOs.Create;

public class CopyCreateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(50, ErrorMessage = "Máximo {1} caracteres")]
    public string Code { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una opción")]
    public int BookID { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una opción")]
    public int LocationID { get; set; }
}
