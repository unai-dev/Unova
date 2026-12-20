namespace Unova.Contracts.DTOs.Read;

public class BookingReadDto : UnovaDTO
{
    public DateTime StartTime { get; set; }

    public DateTime PickupDeadline { get; set; }

    public int Status { get; set; }

    public int CopyID { get; set; }

    public string? CopyCode { get; set; }

    public int BookID { get; set; }

    public string? BookTitle { get; set; }

    public int UserID { get; set; }

    public string? UserName { get; set; }
}
