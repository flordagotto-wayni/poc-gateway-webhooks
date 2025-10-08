using Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Models;

public class TransactionStatusUpdatedDto
{
    public string TransactionId { get; set; }
    public TransactionStatusEnum NewStatus { get; set; }
}