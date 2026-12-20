using Microsoft.AspNetCore.Authentication;

namespace Unova.Web.Services;

public static class SessionEndpoints
{
    public static void MapSessionEndpoints(this WebApplication app)
    {
        app.MapGet("/account/logout", (HttpContext context) => SignOut(context, "/login"));
        app.MapGet("/account/expired", (HttpContext context) => SignOut(context, "/login?caducada=true"));

        //Actualiza la cookie tras editar el perfil
        app.MapGet("/account/refresh", async (HttpContext context, SessionService session, string? returnUrl) =>
        {
            try
            {
                await session.Refresh(context);
            }
            catch (ApiException)
            {
                return Results.LocalRedirect("/account/expired");
            }

            return Results.LocalRedirect(SessionService.LocalUrl(returnUrl));
        }).RequireAuthorization();
    }

    private static async Task SignOut(HttpContext context, string redirect)
    {
        //Otra web no puede cerrar la sesion del usuario con un enlace
        if (context.Request.Headers["Sec-Fetch-Site"] == "cross-site")
        {
            context.Response.Redirect("/");
            return;
        }

        await context.SignOutAsync();
        context.Response.Redirect(redirect);
    }
}
