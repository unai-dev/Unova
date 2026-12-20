namespace Unova.Contracts.DTOs.Read;

public class CategoryReadDto : UnovaDTO
{
    public required string Name { get; set; }

    public int BooksCount { get; set; }
}
