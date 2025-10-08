namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;

public interface ICurrentUserService
{
    string? UserId { get; }
}