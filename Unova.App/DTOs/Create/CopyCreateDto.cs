namespace Unova.App.DTOs.Create;

public class CopyCreateDto
{
    [Required]
    [StringLength(50)]
    public string Code { get; set; } = string.Empty;

    public int BookID { get; set; }
    public int LocationID { get; set; }
}
