namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Validators;

public interface IPaginationValid
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}