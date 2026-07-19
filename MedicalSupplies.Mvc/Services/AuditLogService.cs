using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MedicalSupplies.Mvc.Data;
using MedicalSupplies.Mvc.Models;

namespace MedicalSupplies.Mvc.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AuditLogService> _logger;

        public AuditLogService(AppDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<AuditLogService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task LogAsync(string action, string entityName, string? entityId, string result, string? note = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var userName = httpContext?.User?.Identity?.Name ?? "Anonymous";
            var ipAddress = httpContext?.Connection?.RemoteIpAddress?.ToString() ?? "Unknown";

            var log = new AuditLog
            {
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                UserName = userName,
                IpAddress = ipAddress,
                Result = result,
                CreatedAt = DateTime.UtcNow,
                Note = note
            };

            try
            {
                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Audit Log saved: User={User}, IP={IP}, Action={Action}, Entity={Entity}, Id={Id}, Result={Result}, Note={Note}",
                    userName, ipAddress, action, entityName, entityId, result, note);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save Audit Log: Action={Action}, Entity={Entity}", action, entityName);
            }
        }
    }
}
