using Catalog.API.Models;
using Catalog.API.Services;
using Microsoft.AspNetCore.Mvc;
using MicroCommerce.BuildingBlocks.Exceptions;

namespace Catalog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandsController : ControllerBase
{
    private readonly InMemoryCatalogService _catalogService;

    public BrandsController(InMemoryCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet]
    public ActionResult<List<Brand>> GetBrands()
    {
        var brands = _catalogService.GetBrands();
        return Ok(brands);
    }

    [HttpGet("{id}")]
    public ActionResult<Brand> GetBrand(int id)
    {
        var brand = _catalogService.GetBrand(id);

        if (brand == null)
        {
            throw new NotFoundException(nameof(Brand), id);
        }

        return Ok(brand);
    }
}

