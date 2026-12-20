using Unova.App.Contracts.Common;

namespace Unova.App.Contracts;

public interface ILocationService : IUnovaContract<LocationReadDto, LocationDetailDto, LocationCreateDto>, IUnovaEditable<LocationReadDto, LocationCreateDto>
{
}
