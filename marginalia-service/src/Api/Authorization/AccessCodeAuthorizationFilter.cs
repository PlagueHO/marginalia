using Marginalia.Domain.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace Marginalia.Api.Authorization;

/// <summary>
/// Applies the same optional access-code check as the API middleware to an MVC action.
/// </summary>
public sealed class AccessCodeAuthorizationFilter(
    IOptionsMonitor<AccessControlOptions> options,
    ILogger<AccessCodeAuthorizationFilter> logger) : IAuthorizationFilter
{
    /// <inheritdoc />
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (!AccessCodeAuthorization.IsAuthorized(context.HttpContext.Request, options.CurrentValue.AccessCode))
        {
            logger.LogWarning("Access code validation failed for protected endpoint.");
            context.Result = new UnauthorizedObjectResult(new { error = "Access code required" });
        }
    }
}
