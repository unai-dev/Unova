namespace Unova.Contracts.DTOs.Detail;

public class AuthorDetailDto : AuthorReadDto
{
    public List<BookReadDto> Books { get; set; } = new List<BookReadDto>();
}
