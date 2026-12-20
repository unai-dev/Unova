namespace Unova.Contracts.DTOs.Auth;

public class ClaimDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [EmailAddress(ErrorMessage = "Email no válido")]
    public string Email { get; set; } = string.Empty;
}
