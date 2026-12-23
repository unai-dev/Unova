using Unova.Contracts.DTOs.Create;
using Unova.Contracts.DTOs.Read;

namespace Unova.Web.Components.Pages.Admin;

public partial class Addresses
{
    private static AddressCreateDto ToForm(AddressReadDto x) => new()
    {
        Code = x.Code,
        MainAddress = x.MainAddress,
        SecondAddress = x.SecondAddress,
        District = x.District,
        PostalCode = x.PostalCode,
        City = x.City,
        Country = x.Country,
    };
}
