namespace Unova.Contracts.DTOs.Create;

public class CategoryCreateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(55, ErrorMessage = "Máximo {1} caracteres")]
    public string Name { get; set; } = string.Empty;
}
