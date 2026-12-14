namespace Unova.App.DTOs.Create;

public class InventoryCreateDto
{
    #region Properties
    [StringLength(2000)]
    public string? Observations { get; set; }
    #endregion

    #region Related Properties
    public int BookID { get; set; }
    #endregion
}
