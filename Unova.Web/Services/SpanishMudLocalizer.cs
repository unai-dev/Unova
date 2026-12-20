using Microsoft.Extensions.Localization;
using MudBlazor;

namespace Unova.Web.Services;

public class SpanishMudLocalizer : MudLocalizer
{
    private static readonly Dictionary<string, string> Texts = new()
    {
        ["MudDataGridPager_RowsPerPage"] = "Filas por página:",
        ["MudDataGridPager_InfoFormat"] = "{first_item}-{last_item} de {all_items}",
        ["MudDataGridPager_FirstPage"] = "Primera página",
        ["MudDataGridPager_PreviousPage"] = "Página anterior",
        ["MudDataGridPager_NextPage"] = "Página siguiente",
        ["MudDataGridPager_LastPage"] = "Última página",
        ["MudDataGrid_Sort"] = "Ordenar",
        ["MudDataGrid_Unsort"] = "Quitar orden",
        ["MudDataGrid_Loading"] = "Cargando…",
        ["MudDialog_Close"] = "Cerrar",
        ["MudSnackbar_Close"] = "Cerrar",
        ["MudBaseDatePicker_Open"] = "Abrir calendario",
        ["MudTimePicker_Open"] = "Abrir reloj",
    };

    public override LocalizedString this[string key] =>
        Texts.TryGetValue(key, out var text) ? new(key, text) : new(key, key, resourceNotFound: true);

    public override LocalizedString this[string key, params object[] arguments] =>
        Texts.TryGetValue(key, out var text)
            ? new(key, string.Format(text, arguments))
            : new(key, key, resourceNotFound: true);
}
