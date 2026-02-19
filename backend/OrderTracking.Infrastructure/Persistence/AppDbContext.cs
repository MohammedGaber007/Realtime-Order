using Microsoft.EntityFrameworkCore;
using OrderTracking.Domain.Entities;


namespace OrderTracking.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            e.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(200);

            e.HasIndex(x => x.Email).IsUnique();

            e.Property(x => x.CreatedAt).IsRequired();

            e.HasMany(x => x.Orders)
             .WithOne(x => x.Customer)
             .HasForeignKey(x => x.CustomerId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(500);

            e.Property(x => x.Amount)
                .HasPrecision(18, 2);

            e.Property(x => x.CreatedAt).IsRequired();

            e.HasIndex(x => new { x.CustomerId, x.CreatedAt });
        });

        base.OnModelCreating(modelBuilder);
    }
}