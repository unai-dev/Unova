using Unova.Contracts;

namespace Unova.Web.Components.Pages.Admin;

public partial class Bookings
{
    private static readonly Dictionary<int, string> Statuses = new() { [BookingRules.ACTIVE] = "Activa", [BookingRules.EXPIRED] = "Caducada" };

    private int status;
}
