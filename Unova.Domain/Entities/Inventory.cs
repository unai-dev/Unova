using Unova.Domain.Entities.Common;

namespace Unova.Domain.Entities;

public class Inventory : UnovaEntity
{
    public int Total { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }
    public int AvailableCopies { get; set; }
    public int ReservedCopies { get; set; }
    public string? Observations { get; set; }

    public int BookID { get; set; }
    public Book? Book { get; set; }

    public int UserID { get; set; }
    public User? User { get; set; }
}
