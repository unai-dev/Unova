using Microsoft.AspNetCore.Components;
using Unova.Contracts.DTOs.Read;
using Unova.Web.Services;

namespace Unova.Web.Components.Pages.Admin;

public partial class Resources
{
    [Inject] private ApiClient Api { get; set; } = default!;

    private int language;
    private Dictionary<int, string> languages = [];

    private async Task LoadLookups() =>
        languages = (await Api.List<LanguageReadDto>("api/languages")).ToDictionary(x => x.ID, x => x.Name);
}
