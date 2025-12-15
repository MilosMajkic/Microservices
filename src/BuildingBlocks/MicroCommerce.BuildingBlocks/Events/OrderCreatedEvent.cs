namespace MicroCommerce.BuildingBlocks.Events;

/// <summary>
/// Event published when an order is created
/// </summary>
public class OrderCreatedEvent : IntegrationEvent
{
    public string BuyerId { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

