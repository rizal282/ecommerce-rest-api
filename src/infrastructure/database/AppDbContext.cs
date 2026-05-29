using Microsoft.EntityFrameworkCore;
using ModularCommerceApi.modules.product.models;

namespace ModularCommerceApi.infrastructure.database;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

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
    }
}
