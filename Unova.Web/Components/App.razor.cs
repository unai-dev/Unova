using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;

namespace Unova.Web.Components;

public partial class App
{
    [CascadingParameter] private HttpContext HttpContext { get; set; } = default!;

    //Login y registro son estaticos porque tienen que escribir la cookie en la respuesta
    private IComponentRenderMode? Mode => HttpContext.AcceptsInteractiveRouting()
        ? new InteractiveServerRenderMode(prerender: false)
        : null;
}
