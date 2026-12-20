namespace Unova.Contracts.DTOs.Detail;

public class BookDetailDto : BookReadDto
{
    public AuthorReadDto? Author { get; set; }
    public CategoryReadDto? Category { get; set; }

    public List<CopyReadDto> Copies { get; set; } = new List<CopyReadDto>();
    public List<BookingReadDto> Bookings { get; set; } = new List<BookingReadDto>();
    public List<InventoryReadDto> Inventories { get; set; } = new List<InventoryReadDto>();
}
