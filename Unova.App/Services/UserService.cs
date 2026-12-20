using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Unova.App.Services;

public class UserService : IUserService
{
    private readonly UserManager<User> _userManager;
    private readonly IMapper _mapper;
    private readonly UnovaDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UserService(UserManager<User> userManager, IMapper mapper, UnovaDbContext context, ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
        _userManager = userManager;
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<UserReadDto>> GetAll()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .ProjectTo<UserReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        var adminIDs = (await AdminClaims().Select(x => x.UserId).ToListAsync()).ToHashSet();
        foreach (var user in users)
            user.IsAdmin = adminIDs.Contains(user.ID);

        return users;
    }

    public async Task<UserReadDto> GetByID(int ID) => await Read<UserReadDto>(ID);

    public async Task<UserDetailDto> GetDetail(int ID) => await Read<UserDetailDto>(ID);

    public async Task<UserDetailDto> GetMe() => await Read<UserDetailDto>(_currentUser.UserID);

    private async Task<T> Read<T>(int ID) where T : UserReadDto
    {
        var user = await _userManager.Users
            .AsNoTracking()
            .ProjectTo<T>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"El usuario con ID {ID} no existe");

        user.IsAdmin = await AdminClaims().AnyAsync(x => x.UserId == ID);

        return user;
    }

    private IQueryable<IdentityUserClaim<int>> AdminClaims() =>
        _context.UserClaims.AsNoTracking().Where(x => x.ClaimType == "admin");

    public async Task<UserReadDto> Update(int ID, UserUpdateDto dto)
    {
        if (await _userManager.Users.AnyAsync(x => x.Id != ID && x.CIF == dto.CIF))
            throw new BadRequestException($"El CIF {dto.CIF} ya está registrado");

        return await Update(ID, dto, user => user.CIF = dto.CIF);
    }

    public async Task<UserReadDto> UpdateMe(ProfileUpdateDto dto) =>
        await Update(_currentUser.UserID, dto, _ => { });

    private async Task<UserReadDto> Update(int ID, ProfileUpdateDto dto, Action<User> apply)
    {
        var user = await _userManager.FindByIdAsync(ID.ToString())
            ?? throw new NotFoundException($"El usuario con ID {ID} no existe");

        if (!await _context.Languages.AnyAsync(x => x.ID == dto.LanguageID))
            throw new NotFoundException($"El idioma con ID {dto.LanguageID} no existe");

        user.UserName = dto.UserName;
        user.LanguageID = dto.LanguageID;
        user.UpdatedAt = DateTime.UtcNow;
        apply(user);

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new BadRequestException($"No se pudo actualizar el usuario: {string.Join(", ", result.Errors.Select(x => x.Description))}");

        return await GetByID(ID);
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

        return await GetByID(user.Id);
    }

    public async Task Delete(int ID)
    {
        var user = await _userManager.FindByIdAsync(ID.ToString())
            ?? throw new NotFoundException($"El usuario con ID {ID} no existe");

        if (!user.IsActive)
            throw new BadRequestException($"El usuario con ID {ID} ya está dado de baja");

        var userHasAnyBooking = await _context.Bookings.AnyAsync(x => x.UserID == ID && x.Status == EBookingStatus.Active);
        if (userHasAnyBooking)
            throw new BadRequestException($"No se puede dar de baja el usuario con ID {ID} porque tiene reservas activas");

        //No permitimos quedarnos sin ningun administrador activo
        var isAdmin = (await _userManager.GetClaimsAsync(user)).Any(x => x.Type == "admin");
        if (isAdmin)
        {
            var admins = await _userManager.GetUsersForClaimAsync(new Claim("admin", "true"));
            if (admins.Count(x => x.IsActive) <= 1)
                throw new BadRequestException("No se puede dar de baja el último administrador");
        }

        //Baja logica: el usuario se conserva para no perder su historial de reservas e inventarios
        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new BadRequestException($"No se pudo dar de baja el usuario: {string.Join(", ", result.Errors.Select(x => x.Description))}");
    }

    public async Task Reactivate(int ID)
    {
        var user = await _userManager.FindByIdAsync(ID.ToString())
            ?? throw new NotFoundException($"El usuario con ID {ID} no existe");

        if (user.IsActive)
            throw new BadRequestException($"El usuario con ID {ID} ya está activo");

        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new BadRequestException($"No se pudo reactivar el usuario: {string.Join(", ", result.Errors.Select(x => x.Description))}");
    }
}