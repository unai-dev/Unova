namespace Unova.Contracts.DTOs.Detail;

public class CopyDetailDto : CopyReadDto
{
    public BookReadDto? Book { get; set; }
    public LocationReadDto? Location { get; set; }
}
