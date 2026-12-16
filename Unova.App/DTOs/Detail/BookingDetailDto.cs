namespace Unova.App.DTOs.Detail;

public class BookingDetailDto : BookingReadDto
{
    public int CopyID { get; set; }
    public CopyReadDto? Copy { get; set; }
    public int UserID { get; set; }
    public UserReadDto? User { get; set; }
}
