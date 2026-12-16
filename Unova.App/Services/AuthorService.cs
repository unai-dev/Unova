

namespace Unova.App.Services;

public class AuthorService : IAuthorService
{
    #region Fields
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;
    #endregion

    #region Constructor
    public AuthorService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }
    #endregion

    #region Methods
    public async Task<IEnumerable<AuthorReadDto>> GetAll()
    {
        var authors = await _context.Authors
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<AuthorReadDto>>(authors);
    }

    public async Task<AuthorReadDto> GetByID(int ID)
    {
        var author = await _context.Authors
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException($"El autor con ID {ID} no existe");
        return _mapper.Map<AuthorReadDto>(author);
    }

    public async Task<AuthorDetailDto> GetDetail(int ID)
    {
        var author = await _context.Authors
            .Include(x => x.Books)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El autor con ID {ID} no existe");

        return _mapper.Map<AuthorDetailDto>(author);
    }

    public async Task<AuthorReadDto> Create(AuthorCreateDto dto)
    {
        var authorExists = await _context.Authors
            .AnyAsync(x => x.Code.Equals(dto.Code));
        if (authorExists)
            throw new BadRequestException($"Ya existe un autor con el código {dto.Code}");

        var author = _mapper.Map<Author>(dto);
        _context.Add(author);
        await _context.SaveChangesAsync();

        return _mapper.Map<AuthorReadDto>(author);
    }

    public async Task Delete(int ID)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException($"El autor con ID {ID} no existe");

        var authorHaveAnyBook = await _context.Books.AnyAsync(x => x.AuthorID == ID);
        if (authorHaveAnyBook)
            throw new BadRequestException($"No se puede eliminar el autor con ID {ID} porque tiene libros asociados");

        _context.Remove(author);
        await _context.SaveChangesAsync();
    }
    #endregion
}