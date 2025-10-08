using MediatR.Pipeline;
using Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Interfaces;

namespace Wayni.PaymentPix.Gateway.Webhooks.Application.Common.Behaviours;

public class LoggingBehaviour<TRequest> : IRequestPreProcessor<TRequest> where TRequest : notnull
{
    private readonly ILogger _logger;
    private readonly ICurrentUserService _currentUser;

    public LoggingBehaviour(
        ILogger<TRequest> logger,
        ICurrentUserService currentUser)
    {
        _logger = logger;
        _currentUser = currentUser;
    }

    public Task Process(TRequest request, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var userId = _currentUser.UserId ?? string.Empty;
        var userName = string.Empty;

        /*if (!string.IsNullOrEmpty(userId))
        {
            userName = await _identityService.GetUserNameAsync(userId);
        }*/

        _logger.LogInformation("WayniApi Request: {Name} {@UserId} {@UserName} {@Request}", requestName, userId, userName, request);
        return Task.CompletedTask;
    }
}
