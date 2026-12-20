namespace Unova.Contracts.DTOs.Auth;

public class LoginDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [EmailAddress(ErrorMessage = "Email no válido")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Campo obligatorio")]
    public string Password { get; set; } = string.Empty;
}
