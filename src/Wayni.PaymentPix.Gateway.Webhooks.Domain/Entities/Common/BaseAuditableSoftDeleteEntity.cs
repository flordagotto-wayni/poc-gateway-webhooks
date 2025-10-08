namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

public class BaseAuditableSoftDeleteEntity<T> : BaseAuditableEntity<T>, ISoftDelete
{
    public DateTime? Deleted { get; set; }
    public string? DeletedBy { get; set; }
    public bool? IsDeleted { get; set; }
}