namespace Unova.App.Services;

public class BookService : IBookService
{
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public BookService(IMapper mapper, UnovaDbContext context, ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<BookReadDto>> GetAll()
    {
        var books = await _context.Books
            .AsNoTracking()
            .ProjectTo<BookReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return books;
    }

    public async Task<BookReadDto> GetByID(int ID)
    {
        var book = await _context.Books
            .AsNoTracking()
            .ProjectTo<BookReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El libro con ID {ID} no existe");

        return book;
    }

    public async Task<BookDetailDto> GetDetail(int ID)
    {
        var book = await _context.Books
            .AsNoTracking()
            .ProjectTo<BookDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El libro con ID {ID} no existe");

        //Los inventarios son solo para administradores
        if (!_currentUser.IsAdmin)
            book.Inventories.Clear();

        return book;
    }

    public async Task<BookReadDto> Create(BookCreateDto dto)
    {
        var bookExists = await _context.Books.AnyAsync(x => x.ISBN.Equals(dto.ISBN));
        if (bookExists)
            throw new BadRequestException($"Ya existe un libro con el ISBN {dto.ISBN}");

        var categoryExists = await _context.Categories.AnyAsync(x => x.ID == dto.CategoryID);
        if (!categoryExists)
            throw new NotFoundException($"La categoría con ID {dto.CategoryID} no existe");

        var authorExists = await _context.Authors.AnyAsync(x => x.ID == dto.AuthorID);
        if (!authorExists)
            throw new NotFoundException($"El autor con ID {dto.AuthorID} no existe");

        //Si la fecha es mayor a la fecha actual, lanzamos badrequest
        if (dto.PublicationAt > DateTime.UtcNow)
            throw new BadRequestException($"La fecha de publicación no puede ser posterior a la fecha actual");

        var book = _mapper.Map<Book>(dto);

        _context.Add(book);
        await _context.SaveChangesAsync();
        return await GetByID(book.ID);
    }

    public async Task<BookReadDto> Update(int ID, BookCreateDto dto)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El libro con ID {ID} no existe");

        var duplicated = await _context.Books.AnyAsync(x => x.ID != ID && x.ISBN == dto.ISBN);
        if (duplicated)
            throw new BadRequestException($"Ya existe un libro con el ISBN {dto.ISBN}");

        if (!await _context.Categories.AnyAsync(x => x.ID == dto.CategoryID))
            throw new NotFoundException($"La categoría con ID {dto.CategoryID} no existe");

        if (!await _context.Authors.AnyAsync(x => x.ID == dto.AuthorID))
            throw new NotFoundException($"El autor con ID {dto.AuthorID} no existe");

        if (dto.PublicationAt > DateTime.UtcNow)
            throw new BadRequestException("La fecha de publicación no puede ser posterior a la fecha actual");

        _mapper.Map(dto, book);

        book.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetByID(ID);
    }

    public async Task Delete(int ID)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El libro con ID {ID} no existe");

        var bookHasAnyCopy = await _context.Copies.AnyAsync(x => x.BookID == ID);
        if (bookHasAnyCopy)
            throw new BadRequestException($"No se puede eliminar el libro con ID {ID} porque tiene ejemplares asociados");

        var bookHasAnyInventory = await _context.Inventories.AnyAsync(x => x.BookID == ID);
        if (bookHasAnyInventory)
            throw new BadRequestException($"No se puede eliminar el libro con ID {ID} porque tiene inventarios asociados");

        _context.Remove(book);
        await _context.SaveChangesAsync();
    }
}