using Microsoft.AspNetCore.Mvc;

namespace Identity.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            service = "Identity Service",
            version = "1.0.0",
            status = "Running",
            endpoints = new
            {
                register = new
                {
                    method = "POST",
                    path = "/api/auth/register",
                    description = "Register a new user",
                    example = new
                    {
                        email = "user@example.com",
                        password = "Password123!",
                        firstName = "John",
                        lastName = "Doe"
                    }
                },
                login = new
                {
                    method = "POST",
                    path = "/api/auth/login",
                    description = "Login user and get JWT token",
                    example = new
                    {
                        email = "user@example.com",
                        password = "Password123!"
                    }
                }
            },
            instructions = "Visit the root URL (/) to see the interactive HTML page. Use POST method to register or login. Use tools like Postman, curl, or JavaScript fetch API."
        });
    }
}

