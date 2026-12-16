using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Unova.App.Services;

public class UserService : IUserService
{
    #region Fields
    private readonly UserManager<User> _userManager;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _accessor;
    private readonly UnovaDbContext _context;
    #endregion

    #region Constructor
    public UserService(UserManager<User> userManager, IMapper mapper, IHttpContextAccessor accessor, UnovaDbContext context)
    {
        _userManager = userManager;
        _mapper = mapper;
        _accessor = accessor;
        _context = context;
    }
    #endregion

    #region Methods
    public async Task<IEnumerable<UserReadDto>> GetAll()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .ToListAsync();
        return _mapper.Map<IEnumerable<UserReadDto>>(users);
    }

    public async Task<UserReadDto> GetByID(int ID)
    {
        var user = await _userManager.FindByIdAsync(ID.ToString())
            ?? throw new NotFoundException($"El usuario con ID {ID} no existe");
        return _mapper.Map<UserReadDto>(user);
    }

    public async Task<UserDetailDto> GetDetail(int ID)
    {
        var user = await _userManager.Users
            .Include(x => x.Bookings)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ID)
            ?? throw new NotFoundException($"El usuario con ID {ID} no existe");

        return _mapper.Map<UserDetailDto>(user);
    }

    public async Task<UserDetailDto> GetMe()
    {
        var claim = _accessor.HttpContext?.User.Claims.FirstOrDefault(x => x.Type == "email")
            ?? throw new BadRequestException("No se pudo obtener el usuario autenticado");

        var user = await _userManager.Users
            .Include(x => x.Bookings)
            .Include(x => x.Language)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == claim.Value)
            ?? throw new NotFoundException($"El usuario con email {claim.Value} no existe");

        return _mapper.Map<UserDetailDto>(user);
    }

    public async Task<UserReadDto> Create(UserCreateDto dto)
    {
        var existsEmail = await _userManager.FindByEmailAsync(dto.Email);
        if (existsEmail is not null)
            throw new BadRequestException($"El email {dto.Email} ya está registrado");

        var existsCIF = await _userManager.Users.AnyAsync(x => x.CIF.Equals(dto.CIF));
        if (existsCIF)
            throw new BadRequestException($"El CIF {dto.CIF} ya está registrado");

        var existsLanguage = await _context.Languages.AnyAsync(x => x.ID == dto.LanguageID);
        if (!existsLanguage)
            throw new NotFoundException($"El idioma con ID {dto.LanguageID} no existe");

        var user = _mapper.Map<User>(dto);
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            throw new BadRequestException($"No se pudo crear el usuario: {string.Join(", ", result.Errors.Select(x => x.Description))}");

        return _mapper.Map<UserReadDto>(user);
    }

    public async Task Delete(int ID)
    {
        var user = await _userManager.FindByIdAsync(ID.ToString())
            ?? throw new NotFoundException($"El usuario con ID {ID} no existe");

        var userHasAnyBooking = await _context.Bookings.AnyAsync(x => x.UserID == ID && x.Status == EBookingStatus.Active);
        if (userHasAnyBooking)
            throw new BadRequestException($"No se puede eliminar el usuario con ID {ID} porque tiene reservas activas");

        await _userManager.DeleteAsync(user);
    }
    #endregion
}