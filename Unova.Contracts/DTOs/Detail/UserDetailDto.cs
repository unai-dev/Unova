namespace Unova.Contracts.DTOs.Detail;

public class UserDetailDto : UserReadDto
{
    public LanguageReadDto? Language { get; set; }
    public List<BookingReadDto> Bookings { get; set; } = new List<BookingReadDto>();
    public List<InventoryReadDto> Inventories { get; set; } = new List<InventoryReadDto>();
}
