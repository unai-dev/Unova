using Unova.App.MappingProfiles.Common;

namespace Unova.App.MappingProfiles;

public class ResourceProfile : UnovaProfile<Resource, ResourceReadDto, ResourceDetailDto, ResourceCreateDto>
{
    protected override void ConfigureRead<T>(IMappingExpression<Resource, T> map) => map
        .ForMember(x => x.LanguageCode, opt => opt.MapFrom(x => x.Language!.Iso639Code));
}
