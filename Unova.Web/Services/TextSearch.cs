using System.Globalization;

namespace Unova.Web.Services;

public static class TextSearch
{
    private static readonly CompareInfo Comparer = CultureInfo.GetCultureInfo("es-ES").CompareInfo;

    //Todas las palabras deben aparecer, sin distinguir mayusculas ni acentos
    public static bool Matches(string? text, string? query) =>
        string.IsNullOrWhiteSpace(query)
        || query.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .All(word => Comparer.IndexOf(text ?? "", word, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0);
}
