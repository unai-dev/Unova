using Microsoft.AspNetCore.Components;
using MudBlazor;
using Unova.Web.Services;

namespace Unova.Web.Components.Shared;

//Base de las paginas que cargan datos de la API
public abstract class ApiComponent : ComponentBase
{
    [Inject] protected ApiClient Api { get; set; } = default!;
    [Inject] protected ISnackbar Snackbar { get; set; } = default!;
    [Inject] protected IDialogService Dialogs { get; set; } = default!;

    protected bool Loading { get; private set; } = true;
    protected string? Error { get; private set; }

    protected abstract Task Load();

    protected override Task OnInitializedAsync() => Reload();

    protected async Task Reload()
    {
        try
        {
            await Load();
            Error = null;
        }
        catch (ApiException ex)
        {
            Error = ex.Message;
        }
        finally
        {
            Loading = false;
        }
    }

    protected async Task<bool> Run(Func<Task> action, string success)
    {
        try
        {
            await action();
        }
        catch (ApiException ex)
        {
            Snackbar.Add(ex.Message, Severity.Error);
            return false;
        }

        Snackbar.Add(success, Severity.Success);
        return true;
    }

    protected async Task<bool> Confirm(string title, string text, string yes) =>
        await Dialogs.ShowMessageBoxAsync(title, text, yesText: yes, cancelText: "Volver") == true;
}
