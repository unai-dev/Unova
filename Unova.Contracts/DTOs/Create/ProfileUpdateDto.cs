namespace Unova.Contracts.DTOs.Create;

public class ProfileUpdateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(25, ErrorMessage = "Máximo {1} caracteres")]
    public string UserName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una opción")]
    public int LanguageID { get; set; }
}
