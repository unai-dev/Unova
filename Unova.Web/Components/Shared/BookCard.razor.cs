using Microsoft.AspNetCore.Components;
using Unova.Contracts.DTOs.Read;

namespace Unova.Web.Components.Shared;

public partial class BookCard
{
    [Parameter, EditorRequired] public BookReadDto Book { get; set; } = default!;
}
