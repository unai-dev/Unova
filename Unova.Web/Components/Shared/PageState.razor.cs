using Microsoft.AspNetCore.Components;

namespace Unova.Web.Components.Shared;

public partial class PageState
{
    [Parameter] public bool Loading { get; set; }
    [Parameter] public string? Error { get; set; }
    [Parameter] public EventCallback OnRetry { get; set; }
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
