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
    #endregion

    #region Constructor
    public BookingService(UnovaDbContext context, IMapper mapper, UserManager<User> userManager)
    {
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

    public async Task<BookingReadDto> GetByID(int ID)
    {
        var booking = await _context.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La reserva con ID {ID} no existe");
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
        return _mapper.Map<BookingDetailDto>(booking);
    }

    public async Task<BookingReadDto> Create(BookingCreateDto dto)
    {
        var copy = await _context.Copies.FirstOrDefaultAsync(x => x.ID == dto.CopyID)
            ?? throw new NotFoundException($"El ejemplar con ID {dto.CopyID} no existe");

        if (!copy.IsActive)
            throw new BadRequestException($"El ejemplar con ID {dto.CopyID} no está disponible para reserva");


        var userExists = await _userManager.FindByIdAsync(dto.UserID.ToString())
            ?? throw new NotFoundException($"Usuario con ID {dto.UserID} no existe");

        if (dto.StartTime is null) dto.StartTime = DateTime.UtcNow.AddHours(1);

        if (dto.StartTime < DateTime.UtcNow || dto.StartTime > DateTime.UtcNow.AddMonths(1))
            throw new BadRequestException($"La fecha de inicio no puede ser menor a la fecha actual o mayor a un mes");

        //Validamos stock, si el total de reservas activas da el total, lanzamos badrequest
        var activeBooking = await _context.Bookings
            .AnyAsync(x => x.CopyID == dto.CopyID && x.Status == EBookingStatus.Active);
        if (activeBooking)
            throw new BadRequestException($"El ejemplar {dto.CopyID} ya está reservado");

        var booking = _mapper.Map<Booking>(dto);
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

        _context.Remove(booking);
        await _context.SaveChangesAsync();
    }
    #endregion
}