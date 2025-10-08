namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

public abstract class BaseEntity<T> : HasDomainEventsBase, IEntity<T>
{
    public virtual T Id { get; set; }
}

public abstract class BaseEntity : HasDomainEventsBase, IEntity;
