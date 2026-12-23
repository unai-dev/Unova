using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Unova.Web.Services;

namespace Unova.Web.Components.Layout;

public partial class MainLayout
{
    [Inject] private IJSRuntime JS { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;

    private ErrorBoundary? boundary;
    private bool drawer = true;
    private UnovaPalette theme = UnovaTheme.Find(UnovaTheme.DEFAULT_LIGHT);
    private bool ready;

    protected override async Task OnInitializedAsync()
    {
        //En las paginas estaticas (errores) no hay circuito: el tema lo pone theme.js con las variables CSS
        if (!RendererInfo.IsInteractive)
        {
            ready = true;
            return;
        }

        theme = UnovaTheme.Find(await JS.InvokeAsync<string?>("unovaTheme.get"));
        //No pintamos nada hasta conocer el tema, para que no haya un destello
        ready = true;
    }

    protected override void OnParametersSet() => boundary?.Recover();

    private async Task SetTheme(UnovaPalette selected)
    {
        theme = selected;
        await JS.InvokeVoidAsync("unovaTheme.set", selected.ID);
    }

    private void Logout() => Navigation.NavigateTo("/account/logout", forceLoad: true);
}
