using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Infrastructure.Services;

public class TenantContext : ITenantContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly Microsoft.Extensions.Logging.ILogger<TenantContext> _logger;

    public TenantContext(IHttpContextAccessor httpContextAccessor, Microsoft.Extensions.Logging.ILogger<TenantContext> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public string TenantId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var tenantId = user?.FindFirstValue("TenantId");
            
            if (string.IsNullOrEmpty(tenantId))
            {
                _logger.LogWarning("TenantId claim not found for user: {User}", user?.Identity?.Name ?? "Anonymous");
                return string.Empty;
            }

            return tenantId;
        }
    }
}