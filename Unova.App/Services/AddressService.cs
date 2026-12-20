namespace Unova.App.Services;

public class AddressService : IAddressService
{
    private readonly UnovaDbContext _context;
    private readonly IMapper _mapper;

    public AddressService(UnovaDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AddressReadDto>> GetAll()
    {
        var addresses = await _context.Addresses
            .AsNoTracking()
            .ProjectTo<AddressReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return addresses;
    }

    public async Task<AddressReadDto> GetByID(int ID)
    {
        var address = await _context.Addresses
            .AsNoTracking()
            .ProjectTo<AddressReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La dirección con ID {ID} no existe");

        return address;
    }

    public async Task<AddressDetailDto> GetDetail(int ID)
    {
        var address = await _context.Addresses
            .AsNoTracking()
            .ProjectTo<AddressDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La dirección con ID {ID} no existe");

        return address;
    }

    public async Task<AddressReadDto> Create(AddressCreateDto dto)
    {
        var addressExists = await _context.Addresses
            .AnyAsync(x => x.Code.Equals(dto.Code));

        if (addressExists)
            throw new BadRequestException($"Ya existe una dirección con el código {dto.Code}");

        var address = _mapper.Map<Address>(dto);

        _context.Addresses.Add(address);
        await _context.SaveChangesAsync();

        return await GetByID(address.ID);
    }

    public async Task<AddressReadDto> Update(int ID, AddressCreateDto dto)
    {
        var address = await _context.Addresses.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La dirección con ID {ID} no existe");

        var duplicated = await _context.Addresses.AnyAsync(x => x.ID != ID && x.Code == dto.Code);
        if (duplicated)
            throw new BadRequestException($"Ya existe una dirección con el código {dto.Code}");


        _mapper.Map(dto, address);

        address.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetByID(ID);
    }

    public async Task Delete(int ID)
    {
        var address = await _context.Addresses
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La dirección con ID {ID} no existe");

        _context.Addresses.Remove(address);
        await _context.SaveChangesAsync();
    }
}