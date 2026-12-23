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
            && await Run(() => Api.Delete($"api/bookings/{booking.ID}"), "Reserva cancelada"))
            await Reload();
    }
}
