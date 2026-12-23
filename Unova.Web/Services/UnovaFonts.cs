using System.Text;

namespace Unova.Web.Services;

//Una tipografia de la aplicacion. Sans es la del texto y Book la de los titulos. Query es la familia en Google Fonts (vacia si no hay que descargar nada)
public sealed record UnovaFont(string ID, string Name, string Sans, string Book, string Query);

public static class UnovaFonts
{
    public const string DEFAULT = "unova";

    private const string SANS_FALLBACK = "\"Segoe UI Variable Text\", \"Segoe UI\", system-ui, -apple-system, sans-serif";

    public static readonly IReadOnlyList<UnovaFont> All =
    [
        new("unova", "Unova",
            Sans: $"\"Atkinson Hyperlegible Next\", {SANS_FALLBACK}",
            Book: "Literata, Constantia, \"Iowan Old Style\", \"Palatino Linotype\", Palatino, Georgia, serif",
            Query: "Atkinson+Hyperlegible+Next:wght@400;600;700&family=Literata:opsz,wght@7..72,400..700"),
        new("roboto", "Roboto", Same("Roboto"), Same("Roboto"), "Roboto:wght@400;500;600;700"),
        new("open-sans", "Open Sans", Same("\"Open Sans\""), Same("\"Open Sans\""), "Open+Sans:wght@400;600;700"),
        new("montserrat", "Montserrat", Same("Montserrat"), Same("Montserrat"), "Montserrat:wght@400;600;700"),
        new("lato", "Lato", Same("Lato"), Same("Lato"), "Lato:wght@400;700"),
        new("poppins", "Poppins", Same("Poppins"), Same("Poppins"), "Poppins:wght@400;500;600;700"),
    ];

    private static string Same(string family) => $"{family}, {SANS_FALLBACK}";

    public static UnovaFont Find(string? id) =>
        All.FirstOrDefault(x => x.ID == id) ?? All.First(x => x.ID == DEFAULT);

    //Ids validos para el script que aplica la tipografia antes de pintar (wwwroot/theme.js)
    public static string IDs => string.Join(' ', All.Select(x => x.ID));

    //Una sola hoja de Google Fonts: el navegador solo descarga los ficheros de las familias que se usan
    public static string GoogleUrl { get; } =
        "https://fonts.googleapis.com/css2?family=" + string.Join("&family=", All.Select(x => x.Query)) + "&display=swap";

    //Variables CSS por tipografia. MudBlazor toma sus familias de --sans y --book (app.css)
    public static string Css { get; } = BuildCss();

    private static string BuildCss()
    {
        var css = new StringBuilder();
        foreach (var f in All)
            css.Append($"[data-font={f.ID}]{{--sans:{f.Sans};--book:{f.Book};}}");
        return css.ToString();
    }
}
