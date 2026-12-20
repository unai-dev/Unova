namespace Unova.App.Services;

public class CategoryService : ICategoryService
{
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;

    public CategoryService(IMapper mapper, UnovaDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<CategoryReadDto>> GetAll()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .ProjectTo<CategoryReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return categories;
    }

    public async Task<CategoryReadDto> GetByID(int ID)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .ProjectTo<CategoryReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException($"La categoría con ID {ID} no existe");

        return category;
    }

    public async Task<CategoryDetailDto> GetDetail(int ID)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .ProjectTo<CategoryDetailDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID) ??
            throw new NotFoundException($"La categoría con ID {ID} no existe");

        return category;
    }

    public async Task<CategoryReadDto> Create(CategoryCreateDto dto)
    {
        var categoryExists = await _context.Categories.AnyAsync(x => x.Name.Equals(dto.Name));
        if (categoryExists)
            throw new BadRequestException($"Ya existe una categoría con el nombre {dto.Name}");

        var category = _mapper.Map<Category>(dto);

        _context.Add(category);
        await _context.SaveChangesAsync();

        return await GetByID(category.ID);
    }

    public async Task<CategoryReadDto> Update(int ID, CategoryCreateDto dto)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"La categoría con ID {ID} no existe");

        var duplicated = await _context.Categories.AnyAsync(x => x.ID != ID && x.Name == dto.Name);
        if (duplicated)
            throw new BadRequestException($"Ya existe una categoría con el nombre {dto.Name}");


        _mapper.Map(dto, category);

        category.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetByID(ID);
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
}