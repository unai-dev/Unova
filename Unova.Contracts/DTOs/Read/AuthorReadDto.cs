namespace Unova.Contracts.DTOs.Read;

public class AuthorReadDto : UnovaDTO
{
    public required string Code { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    public int BooksCount { get; set; }
}
