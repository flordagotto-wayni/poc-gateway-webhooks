namespace Wayni.PaymentPix.Gateway.Webhooks.Domain.Entities.Common;

public interface ISoftDelete
{
    DateTime? Deleted { get; set; }
    string? DeletedBy { get; set; }
    public bool? IsDeleted {get;set;}
}