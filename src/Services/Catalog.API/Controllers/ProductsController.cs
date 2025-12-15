using Catalog.API.DTOs;
using Catalog.API.Models;
using Catalog.API.Services;
using Microsoft.AspNetCore.Mvc;
using MicroCommerce.BuildingBlocks.Common;
using MicroCommerce.BuildingBlocks.Exceptions;

namespace Catalog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly InMemoryCatalogService _catalogService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(InMemoryCatalogService catalogService, ILogger<ProductsController> logger)
    {
        _catalogService = catalogService;
        _logger = logger;
    }

    /// <summary>
    /// Get all products with pagination
    /// </summary>
    [HttpGet]
    public ActionResult<PagedResult<ProductDto>> GetProducts(
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? brandId = null,
        [FromQuery] int? typeId = null)
    {
        var result = _catalogService.GetProducts(pageIndex, pageSize, brandId, typeId);
        return Ok(result);
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    [HttpGet("{id}")]
    public ActionResult<ProductDto> GetProduct(int id)
    {
        var product = _catalogService.GetProduct(id);

        if (product == null)
        {
            throw new NotFoundException(nameof(Product), id);
        }

        return Ok(product);
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    [HttpPost]
    public ActionResult<ProductDto> CreateProduct([FromBody] CreateProductDto dto)
    {
        var productDto = _catalogService.CreateProduct(dto);
        return CreatedAtAction(nameof(GetProduct), new { id = productDto.Id }, productDto);
    }

    /// <summary>
    /// Update an existing product
    /// </summary>
    [HttpPut("{id}")]
    public IActionResult UpdateProduct(int id, [FromBody] UpdateProductDto dto)
    {
        _catalogService.UpdateProduct(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Delete a product
    /// </summary>
    [HttpDelete("{id}")]
    public IActionResult DeleteProduct(int id)
    {
        _catalogService.DeleteProduct(id);
        return NoContent();
    }
}

