namespace Unova.Contracts.DTOs.Create;

public class LanguageCreateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(5, ErrorMessage = "Máximo {1} caracteres")]
    public string Iso639Code { get; set; } = string.Empty;
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(55, ErrorMessage = "Máximo {1} caracteres")]
    public string Name { get; set; } = string.Empty;
}
