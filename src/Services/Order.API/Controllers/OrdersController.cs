using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order.API.DTOs;
using Order.API.Models;
using Order.API.Services;
using System.Security.Claims;

namespace Order.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly InMemoryOrderService _orderService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        InMemoryOrderService orderService,
        IHttpClientFactory httpClientFactory,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found");
    }

    /// <summary>
    /// Create a new order from basket
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var buyerId = GetUserId();

        // Get basket items from Basket service
        var basketItems = await GetBasketItemsAsync(buyerId);
        if (basketItems == null || basketItems.Count == 0)
        {
            return BadRequest(new { message = "Basket is empty" });
        }

        var orderItems = basketItems.Select(bi => new OrderItemDto
        {
            ProductId = bi.ProductId,
            ProductName = bi.ProductName,
            UnitPrice = bi.UnitPrice,
            Quantity = bi.Quantity
        }).ToList();

        var order = await _orderService.CreateOrderAsync(buyerId, dto, orderItems);

        // Clear basket after order creation
        await ClearBasketAsync(buyerId);

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    /// <summary>
    /// Get order by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(Guid id)
    {
        var buyerId = GetUserId();
        var order = await _orderService.GetOrderAsync(id, buyerId);

        if (order == null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    /// <summary>
    /// Get all orders for current user
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> GetUserOrders()
    {
        var buyerId = GetUserId();
        var orders = await _orderService.GetUserOrdersAsync(buyerId);
        return Ok(orders);
    }

    /// <summary>
    /// Update order status (Admin only)
    /// </summary>
    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OrderDto>> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusDto dto)
    {
        if (!Enum.TryParse<OrderStatus>(dto.Status, out var status))
        {
            return BadRequest(new { message = "Invalid status" });
        }

        // For admin, we can update any order - get the order first to find buyerId
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        var updatedOrder = await _orderService.UpdateOrderStatusAsync(id, order.BuyerId, status);
        return Ok(updatedOrder);
    }

    /// <summary>
    /// Get all orders (Admin only)
    /// </summary>
    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<OrderDto>>> GetAllOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return Ok(orders);
    }

    private async Task<List<BasketItemDto>?> GetBasketItemsAsync(string userId)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"http://localhost:5002/api/basket");
            if (response.IsSuccessStatusCode)
            {
                var basket = await response.Content.ReadFromJsonAsync<BasketDto>();
                return basket?.Items;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching basket items");
        }

        return null;
    }

    private async Task ClearBasketAsync(string userId)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            await client.DeleteAsync($"http://localhost:5002/api/basket");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing basket");
        }
    }
}

// Temporary DTOs for basket communication
public class BasketDto
{
    public string UserId { get; set; } = string.Empty;
    public List<BasketItemDto> Items { get; set; } = new();
}

public class BasketItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

