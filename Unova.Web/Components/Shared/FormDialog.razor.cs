using Microsoft.AspNetCore.Components;
using MudBlazor;
using Unova.Web.Services;

namespace Unova.Web.Components.Shared;

public partial class FormDialog<TForm>
{
    private readonly string formID = $"form-{Guid.NewGuid():N}";
    private string? error;
    private bool saving;

    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = default!;
    [Parameter] public FormContext<TForm> Form { get; set; } = default!;
    [Parameter] public RenderFragment<FormContext<TForm>> Fields { get; set; } = default!;
    [Parameter] public Func<TForm, Task> Save { get; set; } = default!;
    [Parameter] public string SubmitText { get; set; } = "Guardar";

    private async Task Submit()
    {
        if (saving) return;

        saving = true;
        error = null;
        try
        {
            await Save(Form.Model);
            Dialog.Close(DialogResult.Ok(true));
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
        finally
        {
            saving = false;
        }
    }
}
