namespace Unova.Contracts.DTOs.Create;

public class UserCreateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [EmailAddress(ErrorMessage = "Email no válido")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(9, ErrorMessage = "Máximo {1} caracteres")]
    public string CIF { get; set; } = string.Empty;
    [Required(ErrorMessage = "Campo obligatorio")]
    public string Password { get; set; } = string.Empty;
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(25, ErrorMessage = "Máximo {1} caracteres")]
    public string UserName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una opción")]
    public int LanguageID { get; set; }
}
