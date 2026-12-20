namespace Unova.Contracts.DTOs.Detail;

public class BookingDetailDto : BookingReadDto
{
    public CopyReadDto? Copy { get; set; }
    public UserReadDto? User { get; set; }
}
