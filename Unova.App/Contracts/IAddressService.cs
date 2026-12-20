using Unova.App.Contracts.Common;

namespace Unova.App.Contracts;

public interface IAddressService : IUnovaContract<AddressReadDto, AddressDetailDto, AddressCreateDto>, IUnovaEditable<AddressReadDto, AddressCreateDto>
{
}