namespace Unova.App.Services;

public class BookService : IBookService
{
    #region Fields
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;
    #endregion

    #region Constructor
    public BookService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }
    #endregion

    #region Methods
    public async Task<IEnumerable<BookReadDto>> GetAll()
    {
        var books = await _context.Books
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<BookReadDto>>(books);
    }

    public async Task<BookReadDto> GetByID(int ID)
    {
        var book = await _context.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El libro con ID {ID} no existe");
        return _mapper.Map<BookReadDto>(book);
    }

    public async Task<BookDetailDto> GetDetail(int ID)
    {
        var book = await _context.Books
            .Include(x => x.Category)
            .Include(x => x.Author)
            .Include(x => x.Copies)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El libro con ID {ID} no existe");
        return _mapper.Map<BookDetailDto>(book);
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
        return _mapper.Map<BookReadDto>(book);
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
    #endregion
}