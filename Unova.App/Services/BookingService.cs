using Microsoft.AspNetCore.Identity;

namespace Unova.App.Services;

public class BookingService : IBookingService
{
    #region Fields
    public const int BOOKINGS_LIMIT = 2;
    public const int BOOKING_PICKUPDEADLINE = 3;

    private readonly UnovaDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUser;
    #endregion

    #region Constructor
    public BookingService(UnovaDbContext context, IMapper mapper, UserManager<User> userManager, ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
    }
    #endregion

    #region Methods
    public async Task<IEnumerable<BookingReadDto>> GetAll()
    {
        var bookings = await _context.Bookings
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<BookingReadDto>>(bookings);
    }

    public async Task<IEnumerable<BookingReadDto>> GetBookingsByUserAsync(int userID)
    {
        var userExists = await _userManager.Users
            .AnyAsync(x => x.Id == userID);
        if (!userExists)
            throw new NotFoundException($"El usuario con ID {userID} no existe");

        var bookings = await _context.Bookings
            .Where(x => x.UserID == userID)
            .Include(x => x.Copy)
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<BookingReadDto>>(bookings);
    }

    public async Task<IEnumerable<BookingReadDto>> GetMine() =>
        await GetBookingsByUserAsync(_currentUser.UserID);

    public async Task<BookingReadDto> GetByID(int ID)
    {
        var booking = await _context.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La reserva con ID {ID} no existe");
        CheckOwner(booking);
        return _mapper.Map<BookingReadDto>(booking);
    }

    public async Task<BookingDetailDto> GetDetail(int ID)
    {
        var booking = await _context.Bookings
            .Include(x => x.Copy)
            .Include(x => x.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La reserva con ID {ID} no existe");
        CheckOwner(booking);
        return _mapper.Map<BookingDetailDto>(booking);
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

        //Validamos stock, si el total de reservas activas da el total, lanzamos badrequest
        var activeBooking = await _context.Bookings
            .AnyAsync(x => x.CopyID == dto.CopyID && x.Status == EBookingStatus.Active);
        if (activeBooking)
            throw new BadRequestException($"El ejemplar con ID {dto.CopyID} ya está reservado");

        var booking = _mapper.Map<Booking>(dto);
        booking.UserID = userID;
        //Agregamos los dias que el usuario tiene para recoger el libro(3)
        booking.PickupDeadline = booking.StartTime.AddDays(BOOKING_PICKUPDEADLINE);

        _context.Add(booking);
        await _context.SaveChangesAsync();
        return _mapper.Map<BookingReadDto>(booking);
    }

    public async Task Delete(int bookingID)
    {
        var booking = await _context.Bookings.FirstOrDefaultAsync(x => x.ID == bookingID)
            ?? throw new NotFoundException($"La reserva con ID {bookingID} no existe");
        CheckOwner(booking);

        _context.Remove(booking);
        await _context.SaveChangesAsync();
    }

    //Solo el propietario de la reserva o un administrador pueden acceder a ella
    private void CheckOwner(Booking booking)
    {
        if (booking.UserID != _currentUser.UserID && !_currentUser.IsAdmin)
            throw new ForbiddenException($"No tienes permisos sobre la reserva con ID {booking.ID}");
    }
    #endregion
}