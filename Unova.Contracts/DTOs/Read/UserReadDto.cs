namespace Unova.Contracts.DTOs.Read;

public class UserReadDto : UnovaDTO
{
    public required string UserName { get; set; }

    public required string Email { get; set; }

    public required string CIF { get; set; }

    public int LanguageID { get; set; }

    public bool IsAdmin { get; set; }
}
