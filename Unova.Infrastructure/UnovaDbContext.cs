using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Unova.Infrastructure;

public class UnovaDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public UnovaDbContext(DbContextOptions<UnovaDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Copy> Copies => Set<Copy>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<Resource> Resources => Set<Resource>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(UnovaDbContext).Assembly);
    }
}
