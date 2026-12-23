using Microsoft.AspNetCore.Components;
using MudBlazor;
using Unova.Contracts;
using Unova.Contracts.DTOs.Detail;
using Unova.Contracts.DTOs.Read;
using Unova.Web.Components.Shared;

namespace Unova.Web.Components.Pages;

public partial class BookPage
{
    private BookDetailDto? book;
    private HashSet<int> mine = [];

    [Parameter] public int ID { get; set; }

    private IEnumerable<CopyReadDto> Copies => book!.Copies.OrderByDescending(x => x.IsAvailable).ThenBy(x => x.Code);

    protected override async Task Load()
    {
        var detail = Api.Get<BookDetailDto>($"api/books/detail/{ID}");
        var bookings = Api.List<BookingReadDto>("api/bookings/me");
        await Task.WhenAll(detail, bookings);

        book = detail.Result;
        mine = bookings.Result.Where(x => x.Status == BookingRules.ACTIVE).Select(x => x.CopyID).ToHashSet();
    }

    private async Task Reserve(CopyReadDto copy)
    {
        var parameters = new DialogParameters<ReserveDialog> { { x => x.Copy, copy } };
        var dialog = await Dialogs.ShowAsync<ReserveDialog>(null, parameters);

        if (await dialog.Result is { Canceled: false })
            Snackbar.Add("Libro reservado", Severity.Success);

        //Tambien al volver: puede que otro usuario lo haya reservado mientras tanto
        await Reload();
    }
}
