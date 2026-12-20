using Unova.Contracts.DTOs.Common;

namespace Unova.Contracts.DTOs.Read;

public class AddressReadDto : UnovaDTO
{
    public required string Code { get; set; }
    public required string MainAddress { get; set; }
    public string? SecondAddress { get; set; }
    public required string District { get; set; }
    public required string PostalCode { get; set; }
    public required string City { get; set; }
    public required string Country { get; set; }
}