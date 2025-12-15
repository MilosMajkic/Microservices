using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("/")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            message = "MicroCommerce API Gateway",
            version = "1.0.0",
            endpoints = new
            {
                catalog = "/api/products",
                brands = "/api/brands",
                productTypes = "/api/producttypes",
                auth = "/api/auth"
            }
        });
    }
}

