namespace Unova.App.DTOs.Create;

public class ResourceCreateDto
{
    [Required]
    [StringLength(55)]
    public string Code { get; set; } = string.Empty;
    [Required]
    public string Text { get; set; } = string.Empty;
    [StringLength(2000)]
    public string? Description { get; set; }

    public int LanguageID { get; set; }
}
