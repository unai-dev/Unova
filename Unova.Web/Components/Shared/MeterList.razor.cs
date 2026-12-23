using Microsoft.AspNetCore.Components;

namespace Unova.Web.Components.Shared;

public partial class MeterList
{
    [Parameter, EditorRequired] public IEnumerable<(string Name, int Value, int Max, string Label)> Items { get; set; } = [];
    [Parameter, EditorRequired] public string Empty { get; set; } = "";
    [Parameter] public bool WarnWhenFull { get; set; }
}
