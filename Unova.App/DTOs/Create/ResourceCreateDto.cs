namespace Unova.App.DTOs.Create;

public class ResourceCreateDto
{
    #region Properties
    [Required]
    [StringLength(55)]
    public string Code { get; set; } = string.Empty;
    [Required]
    public string Text { get; set; } = string.Empty;
    [StringLength(2000)]
    public string? Description { get; set; }
    #endregion

    #region Related Properties
    public int LanguageID { get; set; }
    #endregion
}
