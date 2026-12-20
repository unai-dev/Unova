namespace Unova.Web.Services;

//La API guarda y devuelve las fechas en UTC sin indicar la zona. Aqui se convierten a la hora de la biblioteca
public static class AppTime
{
    public static TimeZoneInfo Zone { get; set; } = TimeZoneInfo.Local;

    public static DateTime Now => ToLocal(DateTime.UtcNow);

    public static DateTime ToLocal(DateTime value) =>
        TimeZoneInfo.ConvertTimeFromUtc(AsUtc(value), Zone);

    public static DateTime ToUtc(DateTime local)
    {
        var value = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);

        //Hora que no existe por el cambio de horario: la movemos a la siguiente valida
        if (Zone.IsInvalidTime(value))
            value = value.AddHours(1);

        return TimeZoneInfo.ConvertTimeToUtc(value, Zone);
    }

    public static string Short(DateTime utc) => ToLocal(utc).ToString("d MMM yyyy, HH:mm");

    public static string Remaining(DateTime utc)
    {
        var left = AsUtc(utc) - DateTime.UtcNow;

        return left switch
        {
            { Ticks: <= 0 } => "Plazo vencido",
            { TotalHours: < 1 } => "Queda menos de 1 hora",
            { TotalHours: < 2 } => "Queda 1 hora",
            { TotalDays: < 1 } => $"Quedan {(int)left.TotalHours} horas",
            { TotalDays: < 2 } => "Queda 1 día",
            _ => $"Quedan {(int)left.TotalDays} días",
        };
    }

    private static DateTime AsUtc(DateTime value) => value.Kind == DateTimeKind.Local
        ? value.ToUniversalTime()
        : DateTime.SpecifyKind(value, DateTimeKind.Utc);
}
