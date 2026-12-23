using Unova.Contracts;
using Unova.Contracts.DTOs.Detail;
using Unova.Contracts.DTOs.Read;

namespace Unova.Web.Components.Pages;

public partial class Home
{
    private UserReadDto? me;
    private List<BookingReadDto> active = [];
    private List<BookReadDto> books = [];

    protected override async Task Load()
    {
        var user = Api.Get<UserDetailDto>("api/users/me");
        var bookings = Api.List<BookingReadDto>("api/bookings/me");
        var catalog = Api.List<BookReadDto>("api/books");
        await Task.WhenAll(user, bookings, catalog);

        me = user.Result;
        active = bookings.Result.Where(x => x.Status == BookingRules.ACTIVE).OrderBy(x => x.PickupDeadline).ToList();
        books = catalog.Result.OrderByDescending(x => x.ID).Take(6).ToList();
    }
}
