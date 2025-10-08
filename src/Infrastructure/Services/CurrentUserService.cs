using Microsoft.AspNetCore.Http;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;
using Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Extensions;

namespace Wayni.PaymentPix.Gateway.Webhooks.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId => _httpContextAccessor.HttpContext?.User.GetUserId();
    public string? UserName => _httpContextAccessor.HttpContext?.User.GetUserName();
}