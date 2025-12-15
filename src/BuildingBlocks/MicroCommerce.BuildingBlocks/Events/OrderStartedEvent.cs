namespace MicroCommerce.BuildingBlocks.Events;

/// <summary>
/// Event published when order process starts
/// </summary>
public class OrderStartedEvent : IntegrationEvent
{
    public Guid OrderId { get; set; }
    public string BuyerId { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
}

