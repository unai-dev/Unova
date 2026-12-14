namespace Unova.App.DTOs.Create;

public class BookInventoryCreateDto
{
    #region Properties
    [StringLength(2000)]
    public string? Observations { get; set; }
    #endregion

    #region Related Properties
    public int BookID { get; set; }
    #endregion
}
