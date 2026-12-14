using Unova.Domain.Entities.Common;

namespace Unova.Domain.Entities;

public class Inventory : UnovaEntity
{
    #region Properties
    public int Total { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }
    public int AvailableCopies { get; set; }
    public int ReservedCopies { get; set; }
    public string? Observations { get; set; }
    #endregion

    #region Related Properties
    public int BookID { get; set; }
    public Book? Book { get; set; }

    public int UserID { get; set; }
    public User? User { get; set; }
    #endregion
}
