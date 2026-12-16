namespace Unova.App.Services;

public class ResourceService : IResourceService
{
    private readonly UnovaDbContext _context;
    private readonly IMapper _mapper;
    private readonly IUserService _userService;

    public ResourceService(UnovaDbContext context, IMapper mapper, IUserService userService)
    {
        _context = context;
        _mapper = mapper;
        _userService = userService;
    }

    public async Task<IEnumerable<ResourceReadDto>> GetAll()
    {
        var resources = await _context.Resources
                        .AsNoTracking()
                        .ToListAsync();
        return _mapper.Map<IEnumerable<ResourceReadDto>>(resources);
    }

    public async Task<ResourceReadDto> GetByID(int ID)
    {
        var resource = await _context.Resources
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El recurso con ID {ID} no existe");

        return _mapper.Map<ResourceReadDto>(resource);
    }

    public async Task<ResourceDetailDto> GetDetail(int ID)
    {
        var resource = await _context.Resources
            .Include(x => x.Language)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El recurso con ID {ID} no existe");

        return _mapper.Map<ResourceDetailDto>(resource);
    }

    public async Task<string> GetRsc(string code)
    {
        var currentUser = await _userService.GetMe();
        var language = currentUser.LanguageID;

        var rsc = await _context.Resources
            .FirstOrDefaultAsync(x => x.Code == code && x.LanguageID == language)
            ?? throw new NotFoundException($"No existe el recurso con código {code} para el idioma con ID {language}");

        return rsc.Text;
    }

    public async Task<ResourceReadDto> Create(ResourceCreateDto dto)
    {
        var resourceExists = await _context.Resources
            .AnyAsync(x => x.Code == dto.Code && x.LanguageID == dto.LanguageID);

        if (resourceExists)
            throw new BadRequestException($"Ya existe un recurso con el código {dto.Code} para el idioma con ID {dto.LanguageID}");

        var languageExists = await _context.Languages
            .AnyAsync(x => x.ID == dto.LanguageID);
        if (!languageExists)
            throw new BadRequestException($"El idioma con ID {dto.LanguageID} no existe");

        var resource = _mapper.Map<Resource>(dto);

        _context.Resources.Add(resource);
        await _context.SaveChangesAsync();

        return _mapper.Map<ResourceReadDto>(resource);
    }

    public async Task Delete(int ID)
    {
        var resource = await _context.Resources
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El recurso con ID {ID} no existe");

        _context.Resources.Remove(resource);
        await _context.SaveChangesAsync();
    }
}
