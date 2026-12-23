using Microsoft.AspNetCore.Components;

namespace Unova.Web.Components.Shared;

public partial class BookCover
{
    [Parameter] public string? Title { get; set; }
    [Parameter] public string? Author { get; set; }
    [Parameter] public int CategoryID { get; set; }
    [Parameter] public bool Small { get; set; }
}
