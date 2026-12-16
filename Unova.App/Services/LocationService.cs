namespace Unova.App.Services;

public class LocationService : ILocationService
{
    #region Fields
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;
    #endregion

    #region Constructor
    public LocationService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }
    #endregion

    #region Methods
    public async Task<IEnumerable<LocationReadDto>> GetAll()
    {
        var locations = await _context.Locations
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<LocationReadDto>>(locations);
    }

    public async Task<LocationReadDto> GetByID(int ID)
    {
        var location = await _context.Locations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La ubicación con ID {ID} no existe");
        return _mapper.Map<LocationReadDto>(location);
    }

    public async Task<LocationDetailDto> GetDetail(int ID)
    {
        var location = await _context.Locations
            .Include(x => x.Copies)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La ubicación con ID {ID} no existe");
        return _mapper.Map<LocationDetailDto>(location);
    }

    public async Task<LocationReadDto> Create(LocationCreateDto dto)
    {
        //Normalizamos para guardar unicamente en mayusculas
        dto.Shelf = dto.Shelf.ToUpper();
        dto.Column = dto.Column.ToUpper();
        dto.Aisle = dto.Aisle.ToUpper();

        var existsLocation = await _context.Locations.AnyAsync(x => x.Code.Equals(dto.Code));

        if (existsLocation)
            throw new BadRequestException($"Ya existe una ubicación con el código {dto.Code}");

        var location = _mapper.Map<Location>(dto);
        _context.Add(location);
        await _context.SaveChangesAsync();
        return _mapper.Map<LocationReadDto>(location);
    }

    public async Task Delete(int ID)
    {
        if (ID == 1)
            throw new BadRequestException($"No se puede eliminar la ubicación con ID {ID} porque es la ubicación de ejemplares ausentes");

        var location = await _context.Locations.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La ubicación con ID {ID} no existe");

        var locationHasAnyCopy = await _context.Copies.AnyAsync(x => x.LocationID == ID);
        if (locationHasAnyCopy)
            throw new BadRequestException($"No se puede eliminar la ubicación con ID {ID} porque tiene ejemplares asociados");

        _context.Remove(location);
        await _context.SaveChangesAsync();
    }
    #endregion
}