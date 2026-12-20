using Unova.App.MappingProfiles.Common;

namespace Unova.App.MappingProfiles;

public class LocationProfile : UnovaProfile<Location, LocationReadDto, LocationDetailDto, LocationCreateDto>
{
    protected override void ConfigureRead<T>(IMappingExpression<Location, T> map) => map
        .ForMember(x => x.CopiesCount, opt => opt.MapFrom(x => x.Copies.Count));
}
