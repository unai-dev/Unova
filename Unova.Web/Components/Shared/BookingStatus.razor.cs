using Microsoft.AspNetCore.Components;

namespace Unova.Web.Components.Shared;

public partial class BookingStatus
{
    [Parameter, EditorRequired] public int Value { get; set; }
}
