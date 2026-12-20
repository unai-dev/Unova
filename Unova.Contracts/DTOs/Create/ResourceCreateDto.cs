namespace Unova.Contracts.DTOs.Create;

public class ResourceCreateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(55, ErrorMessage = "Máximo {1} caracteres")]
    public string Code { get; set; } = string.Empty;
    [Required(ErrorMessage = "Campo obligatorio")]
    public string Text { get; set; } = string.Empty;
    [StringLength(2000, ErrorMessage = "Máximo {1} caracteres")]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una opción")]
    public int LanguageID { get; set; }
}
