namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

public abstract class BaseAuditableEntity<T> : BaseEntity<T>, IBaseAuditableEntity
{
    public DateTimeOffset? Created { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? LastModified { get; set; }
    public string? LastModifiedBy { get; set; }
}

public interface IBaseAuditableEntity
{
    public DateTimeOffset? Created { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? LastModified { get; set; }
    public string? LastModifiedBy { get; set; }
}
