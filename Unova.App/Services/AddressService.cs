namespace Unova.App.Services;

public class AddressService : IAddressService
{
    #region Fields
    private readonly UnovaDbContext _context;
    private readonly IMapper _mapper;
    #endregion

    #region Constructor
    public AddressService(UnovaDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    #endregion

    #region Methods
    public async Task<IEnumerable<AddressReadDto>> GetAll()
    {
        var addresses = await _context.Addresses
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<AddressReadDto>>(addresses);
    }

    public async Task<AddressReadDto> GetByID(int ID)
    {
        var address = await _context.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La dirección con ID {ID} no existe");

        return _mapper.Map<AddressReadDto>(address);
    }

    public async Task<AddressDetailDto> GetDetail(int ID)
    {
        var address = await _context.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La dirección con ID {ID} no existe");

        return _mapper.Map<AddressDetailDto>(address);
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

        return _mapper.Map<AddressReadDto>(address);
    }

    public async Task Delete(int ID)
    {
        var address = await _context.Addresses
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La dirección con ID {ID} no existe");

        _context.Addresses.Remove(address);
        await _context.SaveChangesAsync();
    }
    #endregion
}