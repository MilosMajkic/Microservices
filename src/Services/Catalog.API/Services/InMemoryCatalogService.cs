using Catalog.API.DTOs;
using Catalog.API.Models;
using MicroCommerce.BuildingBlocks.Common;
using MicroCommerce.BuildingBlocks.Exceptions;

namespace Catalog.API.Services;

public class InMemoryCatalogService
{
    private readonly List<Product> _products;
    private readonly List<Brand> _brands;
    private readonly List<ProductType> _types;
    private int _nextProductId = 1;

    public InMemoryCatalogService()
    {
        // Seed data
        _brands = new List<Brand>
        {
            new Brand { Id = 1, Name = "Nike" },
            new Brand { Id = 2, Name = "Adidas" },
            new Brand { Id = 3, Name = "Puma" }
        };

        _types = new List<ProductType>
        {
            new ProductType { Id = 1, Name = "Shoes" },
            new ProductType { Id = 2, Name = "T-Shirts" },
            new ProductType { Id = 3, Name = "Pants" }
        };

        _products = new List<Product>
        {
            new Product
            {
                Id = _nextProductId++,
                Name = "Nike Air Max",
                Description = "Comfortable running shoes",
                Price = 129.99m,
                PictureUrl = "/images/products/nike-air-max.jpg",
                BrandId = 1,
                TypeId = 1,
                Stock = 50,
                CreatedAt = DateTime.UtcNow,
                Brand = _brands[0],
                Type = _types[0]
            },
            new Product
            {
                Id = _nextProductId++,
                Name = "Adidas Ultraboost",
                Description = "Premium running shoes",
                Price = 179.99m,
                PictureUrl = "/images/products/adidas-ultraboost.jpg",
                BrandId = 2,
                TypeId = 1,
                Stock = 30,
                CreatedAt = DateTime.UtcNow,
                Brand = _brands[1],
                Type = _types[0]
            },
            new Product
            {
                Id = _nextProductId++,
                Name = "Nike T-Shirt",
                Description = "Comfortable cotton t-shirt",
                Price = 29.99m,
                PictureUrl = "/images/products/nike-tshirt.jpg",
                BrandId = 1,
                TypeId = 2,
                Stock = 100,
                CreatedAt = DateTime.UtcNow,
                Brand = _brands[0],
                Type = _types[1]
            }
        };
    }

    public PagedResult<ProductDto> GetProducts(int pageIndex, int pageSize, int? brandId, int? typeId)
    {
        var query = _products.AsQueryable();

        if (brandId.HasValue)
        {
            query = query.Where(p => p.BrandId == brandId.Value);
        }

        if (typeId.HasValue)
        {
            query = query.Where(p => p.TypeId == typeId.Value);
        }

        var totalCount = query.Count();

        var products = query
            .OrderBy(p => p.Name)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToList()
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                PictureUrl = p.PictureUrl,
                Brand = p.Brand?.Name ?? string.Empty,
                Type = p.Type?.Name ?? string.Empty,
                Stock = p.Stock
            })
            .ToList();

        return new PagedResult<ProductDto>
        {
            Items = products,
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public ProductDto? GetProduct(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
            return null;

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            PictureUrl = product.PictureUrl,
            Brand = product.Brand?.Name ?? string.Empty,
            Type = product.Type?.Name ?? string.Empty,
            Stock = product.Stock
        };
    }

    public ProductDto CreateProduct(CreateProductDto dto)
    {
        var brand = _brands.FirstOrDefault(b => b.Id == dto.BrandId);
        var type = _types.FirstOrDefault(t => t.Id == dto.TypeId);

        if (brand == null)
            throw new NotFoundException(nameof(Brand), dto.BrandId);
        if (type == null)
            throw new NotFoundException(nameof(ProductType), dto.TypeId);

        var product = new Product
        {
            Id = _nextProductId++,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            PictureUrl = dto.PictureUrl,
            BrandId = dto.BrandId,
            TypeId = dto.TypeId,
            Stock = dto.Stock,
            CreatedAt = DateTime.UtcNow,
            Brand = brand,
            Type = type
        };

        _products.Add(product);

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            PictureUrl = product.PictureUrl,
            Brand = brand.Name,
            Type = type.Name,
            Stock = product.Stock
        };
    }

    public void UpdateProduct(int id, UpdateProductDto dto)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            throw new NotFoundException(nameof(Product), id);

        var brand = _brands.FirstOrDefault(b => b.Id == dto.BrandId);
        var type = _types.FirstOrDefault(t => t.Id == dto.TypeId);

        if (brand == null)
            throw new NotFoundException(nameof(Brand), dto.BrandId);
        if (type == null)
            throw new NotFoundException(nameof(ProductType), dto.TypeId);

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.PictureUrl = dto.PictureUrl;
        product.BrandId = dto.BrandId;
        product.TypeId = dto.TypeId;
        product.Stock = dto.Stock;
        product.UpdatedAt = DateTime.UtcNow;
        product.Brand = brand;
        product.Type = type;
    }

    public void DeleteProduct(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            throw new NotFoundException(nameof(Product), id);

        _products.Remove(product);
    }

    public List<Brand> GetBrands() => _brands.ToList();

    public Brand? GetBrand(int id) => _brands.FirstOrDefault(b => b.Id == id);

    public List<ProductType> GetProductTypes() => _types.ToList();

    public ProductType? GetProductType(int id) => _types.FirstOrDefault(t => t.Id == id);
}

