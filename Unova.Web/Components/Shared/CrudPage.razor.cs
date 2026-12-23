using Microsoft.AspNetCore.Components;
using MudBlazor;
using Unova.Web.Services;

namespace Unova.Web.Components.Shared;

public partial class CrudPage<T, TForm>
{
    private List<T> items = [];
    private string? query;

    [Parameter, EditorRequired] public string Title { get; set; } = "";
    [Parameter] public string? Text { get; set; }
    [Parameter, EditorRequired] public string Endpoint { get; set; } = "";
    [Parameter] public string NewText { get; set; } = "Añadir";
    [Parameter] public string EditText { get; set; } = "Editar";
    [Parameter] public string EmptyText { get; set; } = "Todavía no hay nada aquí. Añade el primer registro.";
    [Parameter, EditorRequired] public RenderFragment Columns { get; set; } = default!;
    [Parameter] public RenderFragment? Filters { get; set; }
    [Parameter] public RenderFragment<T>? RowActions { get; set; }
    [Parameter] public RenderFragment<FormContext<TForm>>? Fields { get; set; }

    //Como se nombra un registro en los mensajes
    [Parameter, EditorRequired] public Func<T, string> Name { get; set; } = default!;
    [Parameter] public Func<T, string>? SearchText { get; set; }
    [Parameter] public Func<T, bool>? Filter { get; set; }
    [Parameter] public Func<TForm>? NewForm { get; set; }
    [Parameter] public Func<T, TForm>? ToForm { get; set; }
    [Parameter] public Func<FormContext<TForm>, object>? ToBody { get; set; }
    [Parameter] public Func<Task>? LoadLookups { get; set; }
    [Parameter] public bool CanDelete { get; set; } = true;
    [Parameter] public string DeleteNote { get; set; } = "No se puede deshacer.";

    protected override async Task Load()
    {
        var lookups = LoadLookups?.Invoke() ?? Task.CompletedTask;
        var list = Api.List<T>(Endpoint);
        await Task.WhenAll(lookups, list);
        items = list.Result.OrderByDescending(x => x.ID).ToList();
    }

    public async Task Refresh()
    {
        await Reload();
        StateHasChanged();
    }

    private bool Visible(T item) =>
        (Filter?.Invoke(item) ?? true) && TextSearch.Matches(SearchText?.Invoke(item) ?? Name(item), query);

    private async Task Open(T? item)
    {
        var form = new FormContext<TForm>(item is null ? NewForm!() : ToForm!(item), item is null);
        var parameters = new DialogParameters<FormDialog<TForm>>
        {
            { x => x.Form, form },
            { x => x.Fields, Fields! },
            { x => x.Save, model => Save(item, form) },
        };
        var dialog = await Dialogs.ShowAsync<FormDialog<TForm>>(item is null ? NewText : EditText, parameters);

        if (await dialog.Result is { Canceled: false })
        {
            Snackbar.Add("Cambios guardados", Severity.Success);
            await Reload();
        }
    }

    private Task Save(T? item, FormContext<TForm> form)
    {
        var body = ToBody?.Invoke(form) ?? form.Model;
        return item is null ? Api.Post(Endpoint, body) : Api.Put($"{Endpoint}/{item.ID}", body);
    }

    private async Task Delete(T item)
    {
        if (await Confirm($"¿Eliminar {Name(item)}?", DeleteNote, "Eliminar")
            && await Run(() => Api.Delete($"{Endpoint}/{item.ID}"), "Eliminado"))
            await Reload();
    }
}
