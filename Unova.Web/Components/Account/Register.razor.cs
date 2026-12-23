using Microsoft.AspNetCore.Components;
using Unova.Contracts.DTOs.Create;
using Unova.Contracts.DTOs.Read;
using Unova.Contracts.Responses;
using Unova.Web.Services;

namespace Unova.Web.Components.Account;

public partial class Register
{
    [Inject] private ApiClient Api { get; set; } = default!;
    [Inject] private SessionService Session { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;

    private string? error;
    private List<LanguageReadDto> languages = [];

    [CascadingParameter] private HttpContext HttpContext { get; set; } = default!;
    [SupplyParameterFromForm(FormName = "register")] private UserCreateDto Input { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        Input ??= new();
        try
        {
            languages = await Api.GetWithToken<List<LanguageReadDto>>("api/languages", null);
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
    }

    private async Task Submit()
    {
        try
        {
            await Session.SignIn(HttpContext, await Api.PostAnonymous<AuthResponse>("api/auth/register", Input));
        }
        catch (ApiException ex)
        {
            error = ex.Message;
            return;
        }

        Navigation.NavigateTo("/");
    }
}
