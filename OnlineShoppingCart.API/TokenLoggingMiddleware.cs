namespace OnlineShopping.Api;

using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

public class TokenLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenLoggingMiddleware> _logger;

    public TokenLoggingMiddleware(RequestDelegate next, ILogger<TokenLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        _logger.LogInformation("=== TOKEN INSPECTION ===");
        // Check if the user is authenticated via JWT Bearer
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var username = context.User.Identity.Name ?? context.User.FindFirst("sub")?.Value;
            var roles = string.Join(", ", context.User.Claims.Where(c => c.Type == "role" || c.Type == ClaimTypes.Role).Select(c => c.Value));

            _logger.LogInformation("User: {Username}", username);
            _logger.LogInformation("Roles: {Roles}", roles);

        }
        else
        {
            _logger.LogWarning("api hit by an unauthenticated request.");
        }

        _logger.LogInformation("=====================================");
        // Pass the request down the pipeline
        await _next(context);
    }
}
