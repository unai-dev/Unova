namespace Unova.App.DTOs.Detail;

public class LanguageDetailDto : LanguageReadDto
{
    public List<UserReadDto> Users { get; set; } = new List<UserReadDto>();
}
