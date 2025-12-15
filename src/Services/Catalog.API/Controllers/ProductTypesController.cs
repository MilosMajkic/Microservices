using Catalog.API.Models;
using Catalog.API.Services;
using Microsoft.AspNetCore.Mvc;
using MicroCommerce.BuildingBlocks.Exceptions;

namespace Catalog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductTypesController : ControllerBase
{
    private readonly InMemoryCatalogService _catalogService;

    public ProductTypesController(InMemoryCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet]
    public ActionResult<List<ProductType>> GetProductTypes()
    {
        var types = _catalogService.GetProductTypes();
        return Ok(types);
    }

    [HttpGet("{id}")]
    public ActionResult<ProductType> GetProductType(int id)
    {
        var type = _catalogService.GetProductType(id);

        if (type == null)
        {
            throw new NotFoundException(nameof(ProductType), id);
        }

        return Ok(type);
    }
}

