using Microsoft.AspNetCore.Components;
using Unova.Web.Services;

namespace Unova.Web.Components.Layout;

public partial class ThemeShelf
{
    private static readonly int[] Heights = [30, 26, 32, 27, 31, 28];

    [Parameter, EditorRequired] public UnovaPalette Current { get; set; } = default!;
    [Parameter] public EventCallback<UnovaPalette> OnSelect { get; set; }
}
