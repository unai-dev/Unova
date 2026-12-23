using Microsoft.AspNetCore.Components;

namespace Unova.Web.Components.Shared;

public partial class Status
{
    //ok, warn, off
    [Parameter, EditorRequired] public string Kind { get; set; } = "off";
    [Parameter] public RenderFragment? ChildContent { get; set; }
}
