using Unova.Contracts;
using Unova.Contracts.DTOs.Read;

namespace Unova.Web.Components.Pages.Admin;

public partial class Bookings
{
    //El 0 es el filtro vacio y tambien BookingRules.CANCELLED, por eso el filtro usa sus propios valores
    private static readonly Dictionary<int, string> States = new() { [1] = "Activa", [2] = "Caducada", [3] = "Cancelada" };

    private int state;

    private static int State(BookingReadDto x) => x.Status switch
    {
        BookingRules.ACTIVE => 1,
        BookingRules.EXPIRED => 2,
        _ => 3,
    };
}
