using Microsoft.AspNetCore.Identity;

namespace Unova.Infrastructure;

//Crea el administrador por defecto al crear o migrar la base de datos
public static class AdminSeeder
{
    private const string USER_NAME = "admin";
    private const string CIF = "ADMIN";
    private const int LANGUAGE_ID = 1; //Español, cargado en LanguageConfiguration

    public static DbContextOptionsBuilder UseAdminSeeding(this DbContextOptionsBuilder options, string? email, string? password) => options
        .UseSeeding((context, _) => Seed(context, email, password))
        //EF usa esta variante con MigrateAsync, y la sincrona con Migrate y dotnet ef
        .UseAsyncSeeding((context, _, _) =>
        {
            Seed(context, email, password);
            return Task.CompletedTask;
        });

    private static void Seed(DbContext context, string? email, string? password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        //El seeding se ejecuta en cada migracion: si ya hay un administrador, no se toca nada
        if (context.Set<IdentityUserClaim<int>>().Any(x => x.ClaimType == "admin"))
            return;

        email = email.Trim();
        var normalizedEmail = email.ToUpperInvariant();
        var normalizedUserName = USER_NAME.ToUpperInvariant();

        //Si el email ya esta registrado, la API le asigna el rol al arrancar (ADMIN_EMAIL)
        if (context.Set<User>().Any(x => x.NormalizedEmail == normalizedEmail || x.NormalizedUserName == normalizedUserName))
            return;

        var admin = new User
        {
            UserName = USER_NAME,
            NormalizedUserName = normalizedUserName,
            Email = email,
            NormalizedEmail = normalizedEmail,
            CIF = CIF,
            LanguageID = LANGUAGE_ID,
            LockoutEnabled = true,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        admin.PasswordHash = new PasswordHasher<User>().HashPassword(admin, password);

        context.Add(admin);
        context.SaveChanges();

        context.Add(new IdentityUserClaim<int> { UserId = admin.Id, ClaimType = "admin", ClaimValue = "true" });
        context.SaveChanges();
    }
}
