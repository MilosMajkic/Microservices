namespace MicroCommerce.BuildingBlocks.Events;

/// <summary>
/// Base class for all integration events used for inter-service communication via message broker
/// </summary>
public abstract class IntegrationEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime OccurredOn { get; set; } = DateTime.UtcNow;
}

