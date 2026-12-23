using Microsoft.AspNetCore.Components;
using Unova.Contracts.DTOs.Read;
using Unova.Web.Services;

namespace Unova.Web.Components.Pages.Admin;

public partial class Inventories
{
    [Inject] private ApiClient Api { get; set; } = default!;

    private Dictionary<int, string> books = [];

    private async Task LoadLookups() =>
        books = (await Api.List<BookReadDto>("api/books")).ToDictionary(x => x.ID, x => $"{x.Title} ({x.ISBN})");
}
