using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace Unova.Web.Components.Shared;

public partial class Meter
{
    [Parameter, EditorRequired] public int Value { get; set; }
    [Parameter, EditorRequired] public int Max { get; set; }
    [Parameter, EditorRequired] public string Label { get; set; } = "";

    [Parameter] public bool WarnWhenFull { get; set; }

    private double Ratio => Max <= 0 ? 0 : Math.Clamp(Value / (double)Max, 0, 1);

    //Con cultura invariante porque va en el CSS
    private string Width => (Ratio * 100).ToString("0", CultureInfo.InvariantCulture);
}
