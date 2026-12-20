using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Unova.Contracts.DTOs.Read;
using Unova.Contracts.Responses;

namespace Unova.Web.Services;

public class SessionService(ApiClient api)
{
    public const string TOKEN_CLAIM = "access_token";

    public async Task SignIn(HttpContext context, AuthResponse auth)
    {
        var user = await api.GetWithToken<UserReadDto>("api/users/me", auth.Token);
        await SignIn(context, user, auth.Token, new DateTimeOffset(auth.Expiration.ToUniversalTime()));
    }

    public async Task Refresh(HttpContext context)
    {
        var current = await context.AuthenticateAsync();
        var token = current.Principal?.FindFirst(TOKEN_CLAIM)?.Value;
        if (token is null) return;

        var user = await api.GetWithToken<UserReadDto>("api/users/me", token);
        await SignIn(context, user, token, current.Properties?.ExpiresUtc);
    }

    private static async Task SignIn(HttpContext context, UserReadDto user, string token, DateTimeOffset? expires)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.ID.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Email, user.Email),
            new(TOKEN_CLAIM, token),
        };
        if (user.IsAdmin)
            claims.Add(new Claim("admin", "true"));

        //La cookie caduca a la vez que el token
        await context.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties { IsPersistent = true, ExpiresUtc = expires });
    }

    //Evita redirecciones a otros sitios a traves de returnUrl
    public static string LocalUrl(string? url) =>
        url is ['/', ..] and not ['/', '/' or '\\', ..] && !url.Any(char.IsControl) ? url : "/";
}
