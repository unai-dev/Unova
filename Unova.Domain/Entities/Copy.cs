using Unova.Domain.Entities.Common;

namespace Unova.Domain.Entities;

public class Copy : UnovaEntity
{
    public string Code { get; set; } = null!;

    public int BookID { get; set; }
    public Book? Book { get; set; }
    public int LocationID { get; set; }
    public Location? Location { get; set; }

    public List<Booking> Bookings { get; set; } = new List<Booking>();
}
