namespace Unova.App.Services;

public class LanguageService : ILanguageService
{
    #region Fields
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;
    #endregion

    #region Constructor
    public LanguageService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }
    #endregion

    #region Methods
    public async Task<IEnumerable<LanguageReadDto>> GetAll()
    {
        var languages = await _context.Languages
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<LanguageReadDto>>(languages);
    }

    public async Task<LanguageReadDto> GetByID(int ID)
    {
        var language = await _context.Languages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El idioma con ID {ID} no existe");
        return _mapper.Map<LanguageReadDto>(language);
    }

    public async Task<LanguageDetailDto> GetDetail(int ID)
    {
        var language = await _context.Languages
            .Include(x => x.Users)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El idioma con ID {ID} no existe");
        return _mapper.Map<LanguageDetailDto>(language);
    }

    public async Task<LanguageReadDto> Create(LanguageCreateDto dto)
    {
        //Normalizamos para guardar unicamente en mayusculas
        dto.Iso639Code = dto.Iso639Code.ToUpper();

        //Si el codigo ISO o el nombre ya existen, lanzamos badrequest
        var existsLanguage = await _context.Languages
            .AnyAsync(x => x.Iso639Code.Equals(dto.Iso639Code));
        if (existsLanguage)
            throw new BadRequestException($"Ya existe un idioma con el código {dto.Iso639Code}");

        var language = _mapper.Map<Language>(dto);
        _context.Add(language);
        await _context.SaveChangesAsync();
        return _mapper.Map<LanguageReadDto>(language);
    }

    public async Task Delete(int ID)
    {
        var language = await _context.Languages.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El idioma con ID {ID} no existe");

        var languageHasAnyUser = await _context.Users.AnyAsync(x => x.LanguageID == ID);
        if (languageHasAnyUser)
            throw new BadRequestException($"No se puede eliminar el idioma con ID {ID} porque tiene usuarios asociados");

        var languageHasAnyResource = await _context.Resources.AnyAsync(x => x.LanguageID == ID);
        if (languageHasAnyResource)
            throw new BadRequestException($"No se puede eliminar el idioma con ID {ID} porque tiene recursos asociados");

        _context.Remove(language);
        await _context.SaveChangesAsync();
    }
    #endregion
}