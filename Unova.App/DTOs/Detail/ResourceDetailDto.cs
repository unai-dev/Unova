namespace Unova.App.DTOs.Detail;

public class ResourceDetailDto : ResourceReadDto
{
    public int LanguageID { get; set; }
    public LanguageReadDto? Language { get; set; }
}
