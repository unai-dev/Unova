namespace Unova.Contracts;

public static class BookingRules
{
    //Valores de EBookingStatus, que la API devuelve como numero
    public const int CANCELLED = 0;
    public const int EXPIRED = 1;
    public const int ACTIVE = 2;

    //Dias que tiene el usuario para recoger el libro desde el inicio de la reserva
    public const int PICKUP_DAYS = 3;
}
