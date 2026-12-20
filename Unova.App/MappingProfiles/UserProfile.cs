using Unova.App.MappingProfiles.Common;

namespace Unova.App.MappingProfiles;

public class UserProfile : UnovaProfile<User, UserReadDto, UserDetailDto, UserCreateDto>
{
    protected override void ConfigureRead<T>(IMappingExpression<User, T> map) => map
        .ForMember(x => x.IsAdmin, opt => opt.Ignore());
}
