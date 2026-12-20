namespace Unova.Contracts.DTOs.Read;

public class ResourceReadDto : UnovaDTO
{
    public required string Code { get; set; }

    public required string Text { get; set; }

    public string? Description { get; set; }

    public int LanguageID { get; set; }

    public string? LanguageCode { get; set; }
}
