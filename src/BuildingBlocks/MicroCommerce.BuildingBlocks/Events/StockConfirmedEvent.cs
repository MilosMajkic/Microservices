namespace MicroCommerce.BuildingBlocks.Events;

/// <summary>
/// Event published when stock is confirmed for an order
/// </summary>
public class StockConfirmedEvent : IntegrationEvent
{
    public Guid OrderId { get; set; }
    public bool IsConfirmed { get; set; }
}

