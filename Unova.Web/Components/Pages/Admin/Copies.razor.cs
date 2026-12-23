using Microsoft.AspNetCore.Components;
using Unova.Contracts.DTOs.Read;
using Unova.Web.Services;

namespace Unova.Web.Components.Pages.Admin;

public partial class Copies
{
    [Inject] private ApiClient Api { get; set; } = default!;

    private static readonly Dictionary<int, string> States = new() { [1] = "Disponible", [2] = "Reservado", [3] = "Fuera de préstamo" };

    private int state;
    private Dictionary<int, string> books = [];
    private Dictionary<int, string> locations = [];

    private static int State(CopyReadDto x) => !x.IsActive ? 3 : x.IsReserved ? 2 : 1;

    private static string StateKind(CopyReadDto x) => State(x) switch { 1 => "ok", 2 => "warn", _ => "off" };

    private async Task LoadLookups()
    {
        books = (await Api.List<BookReadDto>("api/books")).ToDictionary(x => x.ID, x => $"{x.Title} ({x.ISBN})");
        locations = (await Api.List<LocationReadDto>("api/locations"))
            .ToDictionary(x => x.ID, x => $"{x.Code} ({x.Location}), {x.CopiesCount} de {x.Limit} ocupados");
    }
}
