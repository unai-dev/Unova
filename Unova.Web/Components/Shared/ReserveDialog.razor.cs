using Microsoft.AspNetCore.Components;
using MudBlazor;
using Unova.Contracts.DTOs.Create;
using Unova.Contracts.DTOs.Read;
using Unova.Web.Services;

namespace Unova.Web.Components.Shared;

public partial class ReserveDialog
{
    [Inject] private ApiClient Api { get; set; } = default!;

    private bool later;
    private bool saving;
    private string? error;
    private DateTime? date = AppTime.Now.Date.AddDays(1);
    private TimeSpan? time = new(10, 0, 0);

    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = default!;
    [Parameter] public CopyReadDto Copy { get; set; } = default!;

    private DateTime StartUtc => later && date is not null
        ? AppTime.ToUtc(date.Value.Date + (time ?? TimeSpan.Zero))
        : DateTime.UtcNow.AddHours(1);

    private async Task Reserve()
    {
        if (later && (date is null || time is null))
        {
            error = "Indica el día y la hora.";
            return;
        }
        if (later && StartUtc <= DateTime.UtcNow)
        {
            error = "Esa hora ya ha pasado. Elige una posterior.";
            return;
        }

        saving = true;
        error = null;
        try
        {
            //Sin fecha, la API reserva dentro de una hora
            await Api.Post("api/bookings", new BookingCreateDto { CopyID = Copy.ID, StartTime = later ? StartUtc : null });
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
