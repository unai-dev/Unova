

namespace Unova.App.Services;

public class AuthorService : IAuthorService
{
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;

    public AuthorService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<AuthorReadDto>> GetAll()
    {
        var authors = await _context.Authors
            .AsNoTracking()
            .ProjectTo<AuthorReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return authors;
    }

    public async Task<AuthorReadDto> GetByID(int ID)
    {
        var author = await _context.Authors
            .AsNoTracking()
            .ProjectTo<AuthorReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException($"El autor con ID {ID} no existe");

        return author;
    }

    public async Task<AuthorDetailDto> GetDetail(int ID)
    {
        var author = await _context.Authors
            .AsNoTracking()
            .ProjectTo<AuthorDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El autor con ID {ID} no existe");

        return author;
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

        return await GetByID(author.ID);
    }

    public async Task<AuthorReadDto> Update(int ID, AuthorCreateDto dto)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El autor con ID {ID} no existe");

        var duplicated = await _context.Authors.AnyAsync(x => x.ID != ID && x.Code == dto.Code);
        if (duplicated)
            throw new BadRequestException($"Ya existe un autor con el código {dto.Code}");


        _mapper.Map(dto, author);

        author.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetByID(ID);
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
}