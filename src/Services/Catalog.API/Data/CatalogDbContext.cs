using Catalog.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Data;

public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<ProductType> ProductTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.PictureUrl).HasMaxLength(500);
            entity.HasOne(e => e.Brand)
                  .WithMany(b => b.Products)
                  .HasForeignKey(e => e.BrandId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Type)
                  .WithMany(t => t.Products)
                  .HasForeignKey(e => e.TypeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<ProductType>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>().HasData(
            new Brand { Id = 1, Name = "Nike" },
            new Brand { Id = 2, Name = "Adidas" },
            new Brand { Id = 3, Name = "Puma" }
        );

        modelBuilder.Entity<ProductType>().HasData(
            new ProductType { Id = 1, Name = "Shoes" },
            new ProductType { Id = 2, Name = "T-Shirts" },
            new ProductType { Id = 3, Name = "Pants" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Nike Air Max",
                Description = "Comfortable running shoes",
                Price = 129.99m,
                PictureUrl = "/images/products/nike-air-max.jpg",
                BrandId = 1,
                TypeId = 1,
                Stock = 50,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = 2,
                Name = "Adidas Ultraboost",
                Description = "Premium running shoes",
                Price = 179.99m,
                PictureUrl = "/images/products/adidas-ultraboost.jpg",
                BrandId = 2,
                TypeId = 1,
                Stock = 30,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = 3,
                Name = "Nike T-Shirt",
                Description = "Comfortable cotton t-shirt",
                Price = 29.99m,
                PictureUrl = "/images/products/nike-tshirt.jpg",
                BrandId = 1,
                TypeId = 2,
                Stock = 100,
                CreatedAt = DateTime.UtcNow
            }
        );
    }
}

