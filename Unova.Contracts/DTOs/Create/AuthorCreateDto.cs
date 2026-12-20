namespace Unova.Contracts.DTOs.Create;

public class AuthorCreateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(55, ErrorMessage = "Máximo {1} caracteres")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(55, ErrorMessage = "Máximo {1} caracteres")]
    public string FirstName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(55, ErrorMessage = "Máximo {1} caracteres")]
    public string LastName { get; set; } = string.Empty;
}
