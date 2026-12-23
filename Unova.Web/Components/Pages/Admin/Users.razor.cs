using Microsoft.AspNetCore.Components;
using MudBlazor;
using Unova.Contracts.DTOs.Auth;
using Unova.Contracts.DTOs.Read;
using Unova.Web.Components.Shared;
using Unova.Web.Services;

namespace Unova.Web.Components.Pages.Admin;

public partial class Users
{
    [Inject] private ApiClient Api { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private IDialogService Dialogs { get; set; } = default!;

    private static readonly Dictionary<int, string> States = new() { [1] = "Activo", [2] = "De baja" };

    private CrudPage<UserReadDto, UserForm> crud = default!;
    private Dictionary<int, string> languages = [];
    private int state;

    private async Task LoadLookups() =>
        languages = (await Api.List<LanguageReadDto>("api/languages")).ToDictionary(x => x.ID, x => x.Name);

    private Task MakeAdmin(UserReadDto user) => Act(
        $"¿Hacer administrador a {user.UserName}?",
        "Podrá gestionar el catálogo, las reservas y los usuarios. Tendrá efecto cuando vuelva a iniciar sesión.",
        "Hacer administrador",
        () => Api.Post("api/auth/admin/add", new ClaimDto { Email = user.Email }),
        $"{user.UserName} ya es administrador");

    private Task RemoveAdmin(UserReadDto user) => Act(
        $"¿Quitar el rol de administrador a {user.UserName}?",
        "Conservará el acceso hasta que cierre sesión o caduque, como máximo en 8 horas. Para cortarlo ya, dale de baja.",
        "Quitar rol",
        () => Api.Post("api/auth/admin/remove", new ClaimDto { Email = user.Email }),
        $"{user.UserName} ya no es administrador");

    private Task Deactivate(UserReadDto user) => Act(
        $"¿Dar de baja a {user.UserName}?",
        "Perderá el acceso de inmediato. Su historial se conserva y podrás reactivarlo.",
        "Dar de baja",
        () => Api.Delete($"api/users/{user.ID}"),
        $"{user.UserName} está de baja");

    private Task Reactivate(UserReadDto user) => Act(
        $"¿Reactivar a {user.UserName}?",
        "Podrá volver a iniciar sesión.",
        "Reactivar",
        () => Api.Post($"api/users/reactivate/{user.ID}"),
        $"{user.UserName} vuelve a estar activo");

    private async Task Act(string title, string text, string yes, Func<Task> action, string success)
    {
        if (await Dialogs.ShowMessageBoxAsync(title, text, yesText: yes, cancelText: "Volver") != true) return;

        try
        {
            await action();
            Snackbar.Add(success, Severity.Success);
        }
        catch (ApiException ex)
        {
            Snackbar.Add(ex.Message, Severity.Error);
        }
        await crud.Refresh();
    }
}
