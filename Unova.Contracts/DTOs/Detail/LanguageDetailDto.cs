namespace Unova.Contracts.DTOs.Detail;

public class LanguageDetailDto : LanguageReadDto
{
    public List<UserReadDto> Users { get; set; } = new List<UserReadDto>();
}
