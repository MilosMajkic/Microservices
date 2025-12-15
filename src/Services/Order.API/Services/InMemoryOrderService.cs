using Order.API.DTOs;
using Order.API.Models;
using MicroCommerce.BuildingBlocks.Exceptions;
using OrderModel = Order.API.Models.Order;

namespace Order.API.Services;

public class InMemoryOrderService
{
    private readonly List<OrderModel> _orders = new();
    private readonly ILogger<InMemoryOrderService> _logger;

    public InMemoryOrderService(ILogger<InMemoryOrderService> logger)
    {
        _logger = logger;
    }

    public async Task<OrderDto> CreateOrderAsync(string buyerId, CreateOrderDto dto, List<OrderItemDto> items)
    {
        if (items == null || items.Count == 0)
        {
            throw new ValidationException(new Dictionary<string, string[]>
            {
                { "Items", new[] { "Order must contain at least one item." } }
            });
        }

        var order = new OrderModel
        {
            Id = Guid.NewGuid(),
            BuyerId = buyerId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            Items = items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList(),
            ShippingAddress = new Address
            {
                Street = dto.ShippingAddress.Street,
                City = dto.ShippingAddress.City,
                State = dto.ShippingAddress.State,
                ZipCode = dto.ShippingAddress.ZipCode,
                Country = dto.ShippingAddress.Country
            }
        };

        _orders.Add(order);
        _logger.LogInformation("Order {OrderId} created for buyer {BuyerId}", order.Id, buyerId);

        return MapToDto(order);
    }

    public async Task<OrderDto?> GetOrderAsync(Guid orderId, string buyerId)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId && o.BuyerId == buyerId);
        return order != null ? MapToDto(order) : null;
    }

    public async Task<OrderDto?> GetOrderByIdAsync(Guid orderId)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        return order != null ? MapToDto(order) : null;
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(string buyerId)
    {
        return _orders
            .Where(o => o.BuyerId == buyerId)
            .OrderByDescending(o => o.OrderDate)
            .Select(o => MapToDto(o))
            .ToList();
    }

    public async Task<OrderDto> UpdateOrderStatusAsync(Guid orderId, string buyerId, OrderStatus status)
    {
        // For admin updates, buyerId might not match - find order by ID only
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null)
        {
            throw new NotFoundException("Order", orderId.ToString());
        }

        // If buyerId is provided and doesn't match, only allow if it's the owner
        if (!string.IsNullOrEmpty(buyerId) && order.BuyerId != buyerId)
        {
            throw new NotFoundException("Order", orderId.ToString());
        }

        order.Status = status;
        _logger.LogInformation("Order {OrderId} status updated to {Status}", orderId, status);

        return MapToDto(order);
    }

    public async Task<List<OrderDto>> GetAllOrdersAsync()
    {
        return _orders
            .OrderByDescending(o => o.OrderDate)
            .Select(o => MapToDto(o))
            .ToList();
    }

    private static OrderDto MapToDto(OrderModel order)
    {
        return new OrderDto
        {
            Id = order.Id,
            BuyerId = order.BuyerId,
            OrderDate = order.OrderDate,
            Status = order.Status.ToString(),
            Items = order.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList(),
            ShippingAddress = new AddressDto
            {
                Street = order.ShippingAddress.Street,
                City = order.ShippingAddress.City,
                State = order.ShippingAddress.State,
                ZipCode = order.ShippingAddress.ZipCode,
                Country = order.ShippingAddress.Country
            },
            Total = order.Total
        };
    }
}

