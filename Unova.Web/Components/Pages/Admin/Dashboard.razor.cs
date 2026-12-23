using Unova.Contracts;
using Unova.Contracts.DTOs.Read;

namespace Unova.Web.Components.Pages.Admin;

public partial class Dashboard
{
    private List<BookReadDto> books = [];
    private List<CopyReadDto> copies = [];
    private List<LocationReadDto> locations = [];
    private List<UserReadDto> users = [];
    private List<BookingReadDto> bookings = [];
    private List<BookingReadDto> active = [];

    private int AvailableCopies => copies.Count(x => x.IsAvailable);
    private int ActiveUsers => users.Count(x => x.IsActive);

    private IEnumerable<(string, int, int, string)> Fullest => locations
        .OrderByDescending(x => x.CopiesCount / (double)x.Limit).Take(6)
        .Select(x => (x.Code, x.CopiesCount, x.Limit, $"{x.CopiesCount} de {x.Limit}"));

    private IEnumerable<(string, int, int, string)> Popular
    {
        get
        {
            var top = bookings.GroupBy(x => x.BookID).Select(x => (Title: x.First().BookTitle ?? "", Count: x.Count()))
                .OrderByDescending(x => x.Count).Take(6).ToList();
            return top.Select(x => (x.Title, x.Count, top[0].Count, x.Count == 1 ? "1 reserva" : $"{x.Count} reservas"));
        }
    }

    private IEnumerable<(string, int, int, string)> Categories => books.GroupBy(x => x.CategoryName ?? "")
        .Select(x => (Name: x.Key, Free: x.Sum(b => b.AvailableCopies), Total: x.Sum(b => b.TotalCopies)))
        .Where(x => x.Total > 0).OrderByDescending(x => x.Total).Take(6)
        .Select(x => (x.Name, x.Free, x.Total, $"{x.Free} de {x.Total}"));

    protected override async Task Load()
    {
        var b = Api.List<BookReadDto>("api/books");
        var c = Api.List<CopyReadDto>("api/copies");
        var l = Api.List<LocationReadDto>("api/locations");
        var u = Api.List<UserReadDto>("api/users");
        var r = Api.List<BookingReadDto>("api/bookings");
        await Task.WhenAll(b, c, l, u, r);

        (books, copies, locations, users, bookings) = (b.Result, c.Result, l.Result, u.Result, r.Result);
        active = bookings.Where(x => x.Status == BookingRules.ACTIVE).OrderBy(x => x.PickupDeadline).ToList();
    }
}
