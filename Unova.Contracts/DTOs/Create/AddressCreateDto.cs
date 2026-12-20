namespace Unova.Contracts.DTOs.Create;

public class AddressCreateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(55, ErrorMessage = "Máximo {1} caracteres")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(2000, ErrorMessage = "Máximo {1} caracteres")]
    public string MainAddress { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Máximo {1} caracteres")]
    public string? SecondAddress { get; set; }

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(255, ErrorMessage = "Máximo {1} caracteres")]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(5, ErrorMessage = "Máximo {1} caracteres")]
    public string PostalCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(255, ErrorMessage = "Máximo {1} caracteres")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(255, ErrorMessage = "Máximo {1} caracteres")]
    public string Country { get; set; } = string.Empty;
}