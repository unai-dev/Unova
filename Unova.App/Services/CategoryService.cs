namespace Unova.App.Services;

public class CategoryService : ICategoryService
{
    #region Fields
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;
    #endregion

    #region Constructor
    public CategoryService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }
    #endregion

    #region Methods
    public async Task<IEnumerable<CategoryReadDto>> GetAll()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<CategoryReadDto>>(categories);
    }

    public async Task<CategoryReadDto> GetByID(int ID)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException($"La categoría con ID {ID} no existe");
        return _mapper.Map<CategoryReadDto>(category);
    }

    public async Task<CategoryDetailDto> GetDetail(int ID)
    {
        var category = await _context.Categories
            .Include(x => x.Books)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException($"La categoría con ID {ID} no existe");
        return _mapper.Map<CategoryDetailDto>(category);
    }

    public async Task<CategoryReadDto> Create(CategoryCreateDto dto)
    {
        var categoryExists = await _context.Categories.AnyAsync(x => x.Name.Equals(dto.Name));
        if (categoryExists)
            throw new BadRequestException($"Ya existe una categoría con el nombre {dto.Name}");

        var category = _mapper.Map<Category>(dto);

        _context.Add(category);
        await _context.SaveChangesAsync();

        return _mapper.Map<CategoryReadDto>(category);
    }

    public async Task Delete(int ID)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException($"La categoría con ID {ID} no existe");

        var categoryHasAnyBook = await _context.Books.AnyAsync(x => x.CategoryID == ID);
        if (categoryHasAnyBook)
            throw new BadRequestException($"No se puede eliminar la categoría con ID {ID} porque tiene libros asociados");

        _context.Remove(category);
        await _context.SaveChangesAsync();
    }
    #endregion
}