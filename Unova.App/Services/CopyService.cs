namespace Unova.App.Services;

public class CopyService : ICopyService
{
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;

    public CopyService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<CopyReadDto>> GetAll()
    {
        var copies = await _context.Copies
            .AsNoTracking()
            .ProjectTo<CopyReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return copies;
    }

    public async Task<CopyReadDto> GetByID(int ID)
    {
        var copy = await _context.Copies
            .AsNoTracking()
            .ProjectTo<CopyReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El ejemplar con ID {ID} no existe");

        return copy;
    }

    public async Task<CopyDetailDto> GetDetail(int ID)
    {
        var copy = await _context.Copies
            .AsNoTracking()
            .ProjectTo<CopyDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El ejemplar con ID {ID} no existe");

        return copy;
    }

    public async Task<CopyReadDto> Create(CopyCreateDto dto)
    {
        // Validar que el libro existe
        var bookExists = await _context.Books.AnyAsync(x => x.ID == dto.BookID);
        if (!bookExists)
            throw new NotFoundException($"El libro con ID {dto.BookID} no existe");

        // Validar que no existe un ejemplar duplicado con el mismo código
        var copyExists = await _context.Copies
            .AnyAsync(x => x.Code.Equals(dto.Code));
        if (copyExists)
            throw new BadRequestException($"Ya existe un ejemplar con el código {dto.Code}");

        var location = await _context.Locations.FirstOrDefaultAsync(x => x.ID == dto.LocationID)
            ?? throw new NotFoundException($"La ubicación con ID {dto.LocationID} no existe");

        var totalBooksInLocation = await _context.Copies
            .CountAsync(x => x.LocationID == dto.LocationID);

        if (totalBooksInLocation >= location.Limit)
            throw new BadRequestException($"La ubicación con ID {dto.LocationID} ha alcanzado su límite de ejemplares ({location.Limit})");

        var copy = _mapper.Map<Copy>(dto);

        _context.Add(copy);
        await _context.SaveChangesAsync();
        return await GetByID(copy.ID);
    }

    public async Task<CopyReadDto> Update(int ID, CopyUpdateDto dto)
    {
        var copy = await _context.Copies.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El ejemplar con ID {ID} no existe");

        var duplicated = await _context.Copies.AnyAsync(x => x.ID != ID && x.Code == dto.Code);
        if (duplicated)
            throw new BadRequestException($"Ya existe un ejemplar con el código {dto.Code}");

        //Cambiar el libro falsearia el historial de reservas
        if (dto.BookID != copy.BookID)
        {
            if (await _context.Bookings.AnyAsync(x => x.CopyID == ID))
                throw new BadRequestException($"No se puede cambiar el libro del ejemplar con ID {ID} porque tiene reservas asociadas");

            if (!await _context.Books.AnyAsync(x => x.ID == dto.BookID))
                throw new NotFoundException($"El libro con ID {dto.BookID} no existe");
        }

        if (dto.LocationID != copy.LocationID)
        {
            var location = await _context.Locations.FirstOrDefaultAsync(x => x.ID == dto.LocationID)
                ?? throw new NotFoundException($"La ubicación con ID {dto.LocationID} no existe");

            if (await _context.Copies.CountAsync(x => x.LocationID == dto.LocationID) >= location.Limit)
                throw new BadRequestException($"La ubicación con ID {dto.LocationID} ha alcanzado su límite de ejemplares ({location.Limit})");
        }

        if (!dto.IsActive && await _context.Bookings.AnyAsync(x => x.CopyID == ID && x.Status == EBookingStatus.Active))
            throw new BadRequestException($"No se puede desactivar el ejemplar con ID {ID} porque tiene una reserva activa");

        _mapper.Map<CopyCreateDto, Copy>(dto, copy);
        copy.IsActive = dto.IsActive;

        copy.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetByID(ID);
    }

    public async Task Delete(int ID)
    {
        var copy = await _context.Copies.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El ejemplar con ID {ID} no existe");

        var copyHasBooking = await _context.Bookings.AnyAsync(x => x.CopyID == ID);

        if (copyHasBooking)
            throw new BadRequestException($"No se puede eliminar el ejemplar con ID {ID} porque tiene reservas asociadas");

        _context.Remove(copy);
        await _context.SaveChangesAsync();
    }
}
