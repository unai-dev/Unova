using Unova.App.DTOs.Common;

namespace Unova.App.DTOs.Read;

public class InventoryReadDto : UnovaDTO
{
    #region Properties
    public int Total { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }
    public int AvailableCopies { get; set; }
    public int ReservedCopies { get; set; }
    public string? Observations { get; set; }
    #endregion
}
