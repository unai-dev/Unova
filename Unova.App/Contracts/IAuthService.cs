using Unova.Contracts.DTOs.Auth;
using Unova.Contracts.Responses;

namespace Unova.App.Contracts;

public interface IAuthService
{
    Task<AuthResponse> Login(LoginDto dto);
    Task<AuthResponse> Register(UserCreateDto dto);
    Task MakeAdmin(ClaimDto dto);
    Task RemoveAdmin(ClaimDto dto);
}