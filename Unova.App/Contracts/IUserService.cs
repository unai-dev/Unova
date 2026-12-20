using Unova.App.Contracts.Common;

namespace Unova.App.Contracts;

public interface IUserService : IUnovaContract<UserReadDto, UserDetailDto, UserCreateDto>, IUnovaEditable<UserReadDto, UserUpdateDto>
{
    Task<UserDetailDto> GetMe();
    Task<UserReadDto> UpdateMe(ProfileUpdateDto dto);
    Task Reactivate(int ID);
}
