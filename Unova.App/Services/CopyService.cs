namespace Unova.App.Services;

public class CopyService : ICopyService
{
    #region Fields
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;
    #endregion

    #region Constructor
    public CopyService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }
    #endregion

    #region Methods
    public async Task<IEnumerable<CopyReadDto>> GetAll()
    {
        var copies = await _context.Copies
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<CopyReadDto>>(copies);
    }

    public async Task<CopyReadDto> GetByID(int ID)
    {
        var copy = await _context.Copies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El ejemplar con ID {ID} no existe");
        return _mapper.Map<CopyReadDto>(copy);
    }

    public async Task<CopyDetailDto> GetDetail(int ID)
    {
        var copy = await _context.Copies
            .Include(x => x.Book)
            .Include(x => x.Location)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El ejemplar con ID {ID} no existe");
        return _mapper.Map<CopyDetailDto>(copy);
    }

    public async Task<CopyReadDto> Create(CopyCreateDto dto)
    {
        // Validar que el libro existe
        var bookExists = await _context.Books.AnyAsync(x => x.ID == dto.BookID);
        if (!bookExists)
            throw new NotFoundException($"El libro con ID {dto.BookID} no existe");

        // Validar que no existe un ejemplar duplicado con el mismo código para el mismo l  ibro
        var copyExists = await _context.Copies
            .AnyAsync(x => x.Code.Equals(dto.Code));
        if (copyExists)
            throw new BadRequestException($"Ya existe un ejemplar con el código '{dto.Code}' para el libro con ID {dto.BookID}");

        var location = await _context.Locations.FirstOrDefaultAsync(x => x.ID == dto.LocationID)
            ?? throw new NotFoundException($"La ubicación con ID {dto.LocationID} no existe");

        var totalBooksInLocation = await _context.Copies
            .CountAsync(x => x.LocationID == dto.LocationID);

        if (totalBooksInLocation >= location.Limit)
            throw new BadRequestException($"La ubicación con ID {dto.LocationID} ha alcanzado su límite de ejemplares ({location.Limit})");

        var copy = _mapper.Map<Copy>(dto);

        _context.Add(copy);
        await _context.SaveChangesAsync();
        return _mapper.Map<CopyReadDto>(copy);
    }

    public async Task Delete(int ID)
    {
        var copy = await _context.Copies.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El ejemplar con ID {ID} no existe");

        var copyHasBooking = await _context.Bookings.AnyAsync(x => x.CopyID == ID);

        if (copyHasBooking)
            throw new BadRequestException($"El ejemplar con ID {ID} no puede ser eliminado porque tiene reservas asociadas");

        _context.Remove(copy);
        await _context.SaveChangesAsync();
    }
    #endregion
}
