namespace Unova.App.Services;

public class InventoryService : IInventoryService
{
    private readonly UnovaDbContext _context;
    private readonly IMapper _mapper;
    private readonly IUserService _userService;

    public InventoryService(UnovaDbContext context, IMapper mapper, IUserService userService)
    {
        _context = context;
        _mapper = mapper;
        _userService = userService;
    }

    public async Task<IEnumerable<InventoryReadDto>> GetAll()
    {
        var inventories = await _context.Inventories
            .AsNoTracking()
            .ProjectTo<InventoryReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return inventories;
    }
    public async Task<InventoryReadDto> GetByID(int ID)
    {
        var inventory = await _context.Inventories
            .AsNoTracking()
            .ProjectTo<InventoryReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El inventario con ID {ID} no existe");

        return inventory;
    }

    public async Task<InventoryDetailDto> GetDetail(int ID)
    {
        var inventory = await _context.Inventories
            .AsNoTracking()
            .ProjectTo<InventoryDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El inventario con ID {ID} no existe");

        return inventory;
    }

    public async Task<InventoryReadDto> Create(InventoryCreateDto dto)
    {
        var book = await _context.Books
            .Include(x => x.Copies)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == dto.BookID)
            ?? throw new NotFoundException($"El libro con ID {dto.BookID} no existe");

        var currentUser = await _userService.GetMe();
        var inventory = _mapper.Map<Inventory>(dto);

        var totalCopies = book.Copies.Count();
        var inactiveCopies = book.Copies.Count(x => !x.IsActive);
        var activeCopies = totalCopies - inactiveCopies;
        var reservedCopies = await _context.Bookings
            .CountAsync(x => x.Copy!.BookID == dto.BookID
            && x.Status == EBookingStatus.Active);
        var availableCopies = activeCopies - reservedCopies;

        inventory.Total = totalCopies;
        inventory.Inactive = inactiveCopies;
        inventory.Active = activeCopies;
        inventory.AvailableCopies = availableCopies;
        inventory.ReservedCopies = reservedCopies;
        inventory.UserID = currentUser.ID;

        _context.Inventories.Add(inventory);
        await _context.SaveChangesAsync();

        return await GetByID(inventory.ID);
    }

    public async Task Delete(int ID)
    {
        var inventory = await _context.Inventories
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El inventario con ID {ID} no existe");

        _context.Inventories.Remove(inventory);
        await _context.SaveChangesAsync();
    }
}