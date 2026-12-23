using Microsoft.AspNetCore.Components;

namespace Unova.Web.Components.Shared;

public partial class EmptyState
{
    [Parameter, EditorRequired] public string Title { get; set; } = "";
    [Parameter, EditorRequired] public string Text { get; set; } = "";
    [Parameter] public string? Action { get; set; }
    [Parameter] public string? Href { get; set; }
    [Parameter] public EventCallback OnAction { get; set; }
}
