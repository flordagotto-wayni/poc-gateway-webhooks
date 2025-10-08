using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;

public interface IDomainEventService
{
    Task Publish(DomainEvent domainEvent);
}