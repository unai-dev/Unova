using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

namespace Unova.App.Services;

public class BookingService : IBookingService
{
    public const int BOOKING_PICKUPDEADLINE = BookingRules.PICKUP_DAYS;

    private readonly UnovaDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUser;

    public BookingService(UnovaDbContext context, IMapper mapper, UserManager<User> userManager, ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
    }

    public async Task<IEnumerable<BookingReadDto>> GetAll()
    {
        var bookings = await _context.Bookings
            .AsNoTracking()
            .ProjectTo<BookingReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        return bookings;
    }

    public async Task<IEnumerable<BookingReadDto>> GetBookingsByUserAsync(int userID)
    {
        var userExists = await _userManager.Users
            .AnyAsync(x => x.Id == userID);
        if (!userExists)
            throw new NotFoundException($"El usuario con ID {userID} no existe");

        var bookings = await _context.Bookings
            .Where(x => x.UserID == userID)
            .AsNoTracking()
            .ProjectTo<BookingReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        return bookings;
    }

    public async Task<IEnumerable<BookingReadDto>> GetMine() =>
        await GetBookingsByUserAsync(_currentUser.UserID);

    public async Task<BookingReadDto> GetByID(int ID)
    {
        var booking = await _context.Bookings
            .AsNoTracking()
            .ProjectTo<BookingReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La reserva con ID {ID} no existe");
        CheckOwner(booking.ID, booking.UserID);
        return booking;
    }

    public async Task<BookingDetailDto> GetDetail(int ID)
    {
        var booking = await _context.Bookings
            .AsNoTracking()
            .ProjectTo<BookingDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La reserva con ID {ID} no existe");
        CheckOwner(booking.ID, booking.UserID);
        return booking;
    }

    public async Task<BookingReadDto> Create(BookingCreateDto dto)
    {
        var copy = await _context.Copies.FirstOrDefaultAsync(x => x.ID == dto.CopyID)
            ?? throw new NotFoundException($"El ejemplar con ID {dto.CopyID} no existe");

        if (!copy.IsActive)
            throw new BadRequestException($"El ejemplar con ID {dto.CopyID} no está disponible para reservar");


        //El usuario de la reserva es siempre el del token
        var userID = _currentUser.UserID;
        var userExists = await _userManager.FindByIdAsync(userID.ToString())
            ?? throw new NotFoundException($"El usuario con ID {userID} no existe");

        if (dto.StartTime is null) dto.StartTime = DateTime.UtcNow.AddHours(1);

        if (dto.StartTime < DateTime.UtcNow || dto.StartTime > DateTime.UtcNow.AddMonths(1))
            throw new BadRequestException($"La fecha de inicio debe estar entre la fecha actual y un mes después");

        //Caducamos aqui la reserva vencida de este ejemplar, por si el servicio de caducidad aun no ha pasado
        var now = DateTime.UtcNow;
        await _context.Bookings
            .Where(x => x.CopyID == dto.CopyID && x.Status == EBookingStatus.Active && x.PickupDeadline < now)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, EBookingStatus.Expired)
                .SetProperty(x => x.UpdatedAt, now));

        //Si el ejemplar ya tiene una reserva activa, lanzamos badrequest
        var activeBooking = await _context.Bookings
            .AnyAsync(x => x.CopyID == dto.CopyID && x.Status == EBookingStatus.Active);
        if (activeBooking)
            throw new BadRequestException($"El ejemplar con ID {dto.CopyID} ya está reservado");

        var booking = _mapper.Map<Booking>(dto);
        booking.UserID = userID;
        //Agregamos los dias que el usuario tiene para recoger el libro(3)
        booking.PickupDeadline = booking.StartTime.AddDays(BOOKING_PICKUPDEADLINE);

        _context.Add(booking);

        //El indice unico de reservas activas por ejemplar frena dos peticiones simultaneas
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new BadRequestException($"El ejemplar con ID {dto.CopyID} ya está reservado");
        }

        return await GetByID(booking.ID);
    }

    public async Task Delete(int bookingID)
    {
        var booking = await _context.Bookings.FirstOrDefaultAsync(x => x.ID == bookingID)
            ?? throw new NotFoundException($"La reserva con ID {bookingID} no existe");
        
        if (booking.Status == EBookingStatus.Active)
            throw new BadRequestException($"La reserva esta activa y no puede ser eliminada.");
        
        CheckOwner(booking.ID, booking.UserID);

        _context.Remove(booking);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> Cancel(int ID)
    {
        var booking = await _context.Bookings.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La reserva con ID {ID} no existe");
        CheckOwner(ID, booking.UserID);

        if (booking.Status != EBookingStatus.Active)
            throw new BadRequestException($"La reserva con ID {ID} no está activa");

        booking.Status = EBookingStatus.Cancelled;
        booking.UpdatedAt = DateTime.UtcNow;
        
        return await _context.SaveChangesAsync() > 0;
    }

    //Solo el propietario de la reserva o un administrador pueden acceder a ella
    private void CheckOwner(int bookingID, int ownerID)
    {
        if (ownerID != _currentUser.UserID && !_currentUser.IsAdmin)
            throw new ForbiddenException($"No tienes permisos sobre la reserva con ID {bookingID}");
    }
}