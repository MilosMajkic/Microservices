using Basket.API.DTOs;
using Basket.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Basket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BasketController : ControllerBase
{
    private readonly InMemoryBasketService _basketService;
    private readonly ILogger<BasketController> _logger;

    public BasketController(InMemoryBasketService basketService, ILogger<BasketController> logger)
    {
        _basketService = basketService;
        _logger = logger;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) 
            ?? User.FindFirstValue("sub") 
            ?? throw new UnauthorizedAccessException("User ID not found");
    }

    /// <summary>
    /// Get user's shopping basket
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<BasketDto>> GetBasket()
    {
        var userId = GetUserId();
        var basket = await _basketService.GetBasketAsync(userId);
        return Ok(basket);
    }

    /// <summary>
    /// Add item to basket
    /// </summary>
    [HttpPost("items")]
    public async Task<ActionResult<BasketDto>> AddItem([FromBody] AddBasketItemDto itemDto)
    {
        var userId = GetUserId();
        var basket = await _basketService.AddItemAsync(userId, itemDto);
        return Ok(basket);
    }

    /// <summary>
    /// Update item quantity in basket
    /// </summary>
    [HttpPut("items")]
    public async Task<ActionResult<BasketDto>> UpdateItem([FromBody] UpdateBasketItemDto itemDto)
    {
        var userId = GetUserId();
        var basket = await _basketService.UpdateItemAsync(userId, itemDto);
        return Ok(basket);
    }

    /// <summary>
    /// Remove item from basket
    /// </summary>
    [HttpDelete("items/{productId}")]
    public async Task<IActionResult> RemoveItem(int productId)
    {
        var userId = GetUserId();
        await _basketService.RemoveItemAsync(userId, productId);
        return NoContent();
    }

    /// <summary>
    /// Clear all items from basket
    /// </summary>
    [HttpDelete]
    public async Task<IActionResult> ClearBasket()
    {
        var userId = GetUserId();
        await _basketService.ClearBasketAsync(userId);
        return NoContent();
    }
}

