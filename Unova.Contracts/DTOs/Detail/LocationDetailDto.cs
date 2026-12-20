namespace Unova.Contracts.DTOs.Detail;

public class LocationDetailDto : LocationReadDto
{
    public List<CopyReadDto> Copies { get; set; } = new List<CopyReadDto>();
}
