namespace Unova.App.DTOs.Create;

public class LanguageCreateDto
{
    [Required]
    [StringLength(5)]
    public string Iso639Code { get; set; } = string.Empty;
    [Required]
    [StringLength(55)]
    public string Name { get; set; } = string.Empty;
}
