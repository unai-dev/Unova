using Microsoft.AspNetCore.Components;
using Unova.Contracts.DTOs.Read;

namespace Unova.Web.Components.Shared;

public partial class BookingItem
{
    [Parameter, EditorRequired] public BookingReadDto Booking { get; set; } = default!;
    [Parameter] public EventCallback<BookingReadDto> OnCancel { get; set; }
    //Solo se muestra a los administradores, los unicos que pueden eliminar reservas
    [Parameter] public EventCallback<BookingReadDto> OnDelete { get; set; }
}
