namespace Unova.Contracts.DTOs.Create;

//El email no se edita: identifica al usuario dentro del token
public class UserUpdateDto : ProfileUpdateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(9, ErrorMessage = "Máximo {1} caracteres")]
    public string CIF { get; set; } = string.Empty;
}
