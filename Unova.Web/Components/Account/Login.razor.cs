using Microsoft.AspNetCore.Components;
using Unova.Contracts.DTOs.Auth;
using Unova.Contracts.Responses;
using Unova.Web.Services;

namespace Unova.Web.Components.Account;

public partial class Login
{
    [Inject] private ApiClient Api { get; set; } = default!;
    [Inject] private SessionService Session { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;

    private string? error;

    [CascadingParameter] private HttpContext HttpContext { get; set; } = default!;
    [SupplyParameterFromForm(FormName = "login")] private LoginDto Input { get; set; } = default!;
    [SupplyParameterFromQuery] private string? ReturnUrl { get; set; }
    [SupplyParameterFromQuery(Name = "caducada")] private bool Expired { get; set; }

    protected override void OnInitialized()
    {
        Input ??= new();
        if (HttpMethods.IsGet(HttpContext.Request.Method) && HttpContext.User.Identity?.IsAuthenticated == true)
            Navigation.NavigateTo("/");
    }

    private async Task Submit()
    {
        try
        {
            await Session.SignIn(HttpContext, await Api.PostAnonymous<AuthResponse>("api/auth/login", Input));
        }
        catch (ApiException ex)
        {
            error = ex.Message;
            return;
        }

        Navigation.NavigateTo(SessionService.LocalUrl(ReturnUrl));
    }
}
