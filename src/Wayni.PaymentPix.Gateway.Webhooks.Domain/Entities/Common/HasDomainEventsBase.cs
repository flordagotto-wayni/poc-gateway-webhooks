using System.ComponentModel.DataAnnotations.Schema;

namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

public abstract class HasDomainEventsBase
{
    private List<DomainEvent> _domainEvents = new();
    
    [NotMapped]
    public IEnumerable<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    protected void AddDomainEvent(DomainEvent domainEventBase) => _domainEvents.Add(domainEventBase);

    protected void RemoveDomainEvent(DomainEvent domainEventBase) => _domainEvents.Remove(domainEventBase);
    
    public void ClearDomainEvents() => _domainEvents.Clear();
}