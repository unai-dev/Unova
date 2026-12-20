namespace Unova.Contracts.DTOs.Detail;

public class CategoryDetailDto : CategoryReadDto
{
    public List<BookReadDto> Books { get; set; } = new List<BookReadDto>();
}
