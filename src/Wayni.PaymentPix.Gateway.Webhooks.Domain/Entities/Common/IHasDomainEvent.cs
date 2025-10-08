namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

public interface IHasDomainEvent
{
    public List<DomainEvent> DomainEvents { get; set; }
}