namespace Unova.Contracts.DTOs.Create;

public class BookCreateDto
{
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(55, ErrorMessage = "Máximo {1} caracteres")]
    public string Title { get; set; } = string.Empty;
    [Required(ErrorMessage = "Campo obligatorio")]
    [StringLength(13, ErrorMessage = "Máximo {1} caracteres")]
    public string ISBN { get; set; } = string.Empty;
    [Range(0, int.MaxValue, ErrorMessage = "No puede ser negativo")]
    public int Stock { get; set; }
    [StringLength(255, ErrorMessage = "Máximo {1} caracteres")]
    public string? Synopsis { get; set; }
    public DateTime PublicationAt { get; set; } = DateTime.UtcNow;

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una opción")]
    public int AuthorID { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una opción")]
    public int CategoryID { get; set; }
}
