using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Unova.Web.Services;

namespace Unova.Web.Components.Layout;

public partial class FontPicker
{
    [Inject] private IJSRuntime JS { get; set; } = default!;

    private UnovaFont current = UnovaFonts.Find(UnovaFonts.DEFAULT);

    protected override async Task OnInitializedAsync()
    {
        if (RendererInfo.IsInteractive)
            current = UnovaFonts.Find(await JS.InvokeAsync<string?>("unovaFont.get"));
    }

    private async Task Select(UnovaFont font)
    {
        current = font;
        await JS.InvokeVoidAsync("unovaFont.set", font.ID);
    }
}
