namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

public enum KamiPayEventTypeEnum
{
    TransactionUpdate = 1,
    OtherEvent = 2,
    SomeOtherEvent = 3,
    // ... other actions events
    // also: we could use this EventTypeEnum as a generic events enum for all providers
}