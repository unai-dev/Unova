namespace Unova.App.Services;

public class LanguageService : ILanguageService
{
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;

    public LanguageService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<LanguageReadDto>> GetAll()
    {
        var languages = await _context.Languages
            .AsNoTracking()
            .ProjectTo<LanguageReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return languages;
    }

    public async Task<LanguageReadDto> GetByID(int ID)
    {
        var language = await _context.Languages
            .AsNoTracking()
            .ProjectTo<LanguageReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El idioma con ID {ID} no existe");

        return language;
    }

    public async Task<LanguageDetailDto> GetDetail(int ID)
    {
        var language = await _context.Languages
            .AsNoTracking()
            .ProjectTo<LanguageDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El idioma con ID {ID} no existe");

        return language;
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
        return await GetByID(language.ID);
    }

    public async Task<LanguageReadDto> Update(int ID, LanguageCreateDto dto)
    {
        var language = await _context.Languages.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El idioma con ID {ID} no existe");

        dto.Iso639Code = dto.Iso639Code.ToUpper();

        var duplicated = await _context.Languages.AnyAsync(x => x.ID != ID && x.Iso639Code == dto.Iso639Code);
        if (duplicated)
            throw new BadRequestException($"Ya existe un idioma con el código {dto.Iso639Code}");


        _mapper.Map(dto, language);

        language.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetByID(ID);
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
}