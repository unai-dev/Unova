namespace Unova.App.Services;

public class LocationService : ILocationService
{
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;

    public LocationService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<LocationReadDto>> GetAll()
    {
        var locations = await _context.Locations
            .AsNoTracking()
            .ProjectTo<LocationReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return locations;
    }

    public async Task<LocationReadDto> GetByID(int ID)
    {
        var location = await _context.Locations
            .AsNoTracking()
            .ProjectTo<LocationReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La ubicación con ID {ID} no existe");

        return location;
    }

    public async Task<LocationDetailDto> GetDetail(int ID)
    {
        var location = await _context.Locations
            .AsNoTracking()
            .ProjectTo<LocationDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La ubicación con ID {ID} no existe");

        return location;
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
        return await GetByID(location.ID);
    }

    public async Task<LocationReadDto> Update(int ID, LocationCreateDto dto)
    {
        var location = await _context.Locations.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La ubicación con ID {ID} no existe");

        dto.Shelf = dto.Shelf.ToUpper();
        dto.Column = dto.Column.ToUpper();
        dto.Aisle = dto.Aisle.ToUpper();

        var duplicated = await _context.Locations.AnyAsync(x => x.ID != ID && x.Code == dto.Code);
        if (duplicated)
            throw new BadRequestException($"Ya existe una ubicación con el código {dto.Code}");

        var copiesInLocation = await _context.Copies.CountAsync(x => x.LocationID == ID);
        if (dto.Limit < copiesInLocation)
            throw new BadRequestException($"El límite no puede ser inferior a los {copiesInLocation} ejemplares que ya hay en la ubicación");

        _mapper.Map(dto, location);

        location.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetByID(ID);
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
}