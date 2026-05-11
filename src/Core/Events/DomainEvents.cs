using Wap.Core.Entities;

namespace Wap.Core.Events;

/// <summary>
/// Base interface for all domain events.
/// </summary>
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
}

/// <summary>
/// Domain event raised when a product is created.
/// </summary>
public record ProductCreatedDomainEvent(Product Product) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

/// <summary>
/// Domain event raised when a product is updated.
/// </summary>
public record ProductUpdatedDomainEvent(Product Product) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

/// <summary>
/// Domain event raised when a product is deactivated.
/// </summary>
public record ProductDeactivatedDomainEvent(Product Product) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
