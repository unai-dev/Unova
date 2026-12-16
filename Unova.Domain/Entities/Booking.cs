using Unova.Domain.Entities.Common;

namespace Unova.Domain.Entities;

public class Booking : UnovaEntity
{
    public DateTime StartTime { get; set; }
    public DateTime PickupDeadline { get; set; }
    public EBookingStatus Status { get; set; } = EBookingStatus.Active;

    public int UserID { get; set; }
    public User? User { get; set; }

    public int CopyID { get; set; }
    public Copy? Copy { get; set; }
}

