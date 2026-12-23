using Unova.Contracts;
using Unova.Contracts.DTOs.Read;

namespace Unova.Web.Components.Pages;

public partial class MyBookings
{
    private List<BookingReadDto> bookings = [];

    private List<BookingReadDto> Active => bookings.Where(x => x.Status == BookingRules.ACTIVE).OrderBy(x => x.PickupDeadline).ToList();
    private List<BookingReadDto> Past => bookings.Where(x => x.Status != BookingRules.ACTIVE).OrderByDescending(x => x.PickupDeadline).ToList();

    protected override async Task Load() => bookings = await Api.List<BookingReadDto>("api/bookings/me");

    private async Task Cancel(BookingReadDto booking)
    {
        if (await Confirm($"¿Cancelar la reserva de {booking.BookTitle}?", "El ejemplar quedará libre para otras personas.", "Cancelar reserva")
            && await Run(() => Api.Put($"api/bookings/{booking.ID}", booking), "Reserva cancelada"))
            await Reload();
    }

    private async Task Delete(BookingReadDto booking)
    {
        if (await Confirm($"¿Eliminar la reserva de {booking.BookTitle}?", "Si está activa, el ejemplar quedará libre. La reserva desaparecerá del historial.", "Eliminar")
            && await Run(() => Api.Delete($"api/bookings/{booking.ID}"), "Reserva eliminada"))
            await Reload();
    }
}
