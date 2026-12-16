using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Unova.App.BackgroundServices;

//Caduca las reservas activas cuyo plazo de recogida ya ha pasado
public class BookingExpirationService : BackgroundService
{
    private static readonly TimeSpan INTERVAL = TimeSpan.FromMinutes(1);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BookingExpirationService> _logger;

    public BookingExpirationService(IServiceScopeFactory scopeFactory, ILogger<BookingExpirationService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(INTERVAL);

        do
        {
            //Si falla una pasada se registra el error y se reintenta en la siguiente, sin detener la API
            try
            {
                await ExpireBookings(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Error al caducar las reservas");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ExpireBookings(CancellationToken ct)
    {
        //El DbContext es scoped, por eso se crea un scope nuevo en cada pasada
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<UnovaDbContext>();
        var now = DateTime.UtcNow;

        var expired = await context.Bookings
            .Where(x => x.Status == EBookingStatus.Active && x.PickupDeadline < now)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, EBookingStatus.Expired)
                .SetProperty(x => x.UpdatedAt, now), ct);

        if (expired > 0)
            _logger.LogInformation("{Count} reservas caducadas", expired);
    }
}
