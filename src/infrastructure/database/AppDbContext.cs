using Microsoft.EntityFrameworkCore;
using ModularCommerceApi.modules.product.models;
using ModularCommerceApi.modules.security.models;

namespace ModularCommerceApi.infrastructure.database;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
        public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products", ModuleSchemas.Product);

            entity.HasKey(product => product.Id);

            entity.Property(product => product.Id)
                .HasColumnName("id");

            entity.Property(product => product.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(product => product.Price)
                .HasColumnName("price")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(product => product.Stock)
                .HasColumnName("stock")
                .IsRequired();

            entity.HasData(
                new Product { Id = 1, Name = "Keyboard", Price = 350_000, Stock = 12 },
                new Product { Id = 2, Name = "Mouse", Price = 150_000, Stock = 30 },
                new Product { Id = 3, Name = "Monitor", Price = 1_750_000, Stock = 6 });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", ModuleSchemas.Security);

            entity.HasKey(u => u.Id);

            entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
            entity.Property(u => u.Email).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(20).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
        });
    }
}
