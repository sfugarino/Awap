using Wap.Core.Events;

namespace Wap.Core.Entities;

/// <summary>
/// Base entity class that all domain entities inherit from.
/// Provides common properties like Id and audit fields.
/// </summary>
public abstract class Entity
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public long Id { get; protected set; }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    public IDomainEvent? PopDomainEvent()
    {
        var domainEvent = _domainEvents.FirstOrDefault();
        if (domainEvent is null)
            return null;

        _domainEvents.Remove(domainEvent);
        return domainEvent;
    }
}
