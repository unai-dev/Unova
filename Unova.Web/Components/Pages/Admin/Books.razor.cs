using Microsoft.AspNetCore.Components;
using Unova.Contracts.DTOs.Create;
using Unova.Contracts.DTOs.Read;
using Unova.Web.Services;

namespace Unova.Web.Components.Pages.Admin;

public partial class Books
{
    [Inject] private ApiClient Api { get; set; } = default!;

    private Dictionary<int, string> authors = [];
    private Dictionary<int, string> categories = [];

    private async Task LoadLookups()
    {
        authors = (await Api.List<AuthorReadDto>("api/authors")).ToDictionary(x => x.ID, x => x.FullName);
        categories = (await Api.List<CategoryReadDto>("api/categories")).ToDictionary(x => x.ID, x => x.Name);
    }

    private static BookCreateDto ToForm(BookReadDto x) => new()
    {
        Title = x.Title,
        ISBN = x.ISBN,
        Stock = x.Stock,
        Synopsis = x.Synopsis,
        PublicationAt = x.PublicationAt,
        AuthorID = x.AuthorID,
        CategoryID = x.CategoryID,
    };
}
