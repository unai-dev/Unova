using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Unova.App.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUserService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    private ClaimsPrincipal User => _accessor.HttpContext?.User
        ?? throw new UnauthorizedAccessException("No hay un usuario autenticado");

    //El ID se lee del token, nunca del body de la peticion
    public int UserID => int.TryParse(User.FindFirstValue("userID"), out var ID)
        ? ID
        : throw new UnauthorizedAccessException("El token no contiene el usuario. Vuelve a iniciar sesión");

    public bool IsAdmin => User.HasClaim(x => x.Type == "admin");
}
