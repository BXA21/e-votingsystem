using EVotingSystem.Data;
using EVotingSystem.Models.Entities;
using EVotingSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAuthService _authService;

        public AuditLogService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, IAuthService authService)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _authService = authService;
        }

        public async Task LogActionAsync(string action, string entityType, int? entityID, string? details = null)
        {
            var adminId = _authService.GetCurrentAdminId();
            if (!adminId.HasValue) return;

            var ipAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();

            var auditLog = new AuditLog
            {
                AdminID = adminId.Value,
                Action = action,
                EntityType = entityType,
                EntityID = entityID,
                Details = details,
                IPAddress = ipAddress,
                CreatedDate = DateTime.Now
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task<AuditLogViewModel> GetAuditLogsAsync(DateTime? startDate, DateTime? endDate, string? actionFilter, string? entityTypeFilter, int page = 1, int pageSize = 50)
        {
            var query = _context.AuditLogs.Include(a => a.Admin).AsQueryable();

            if (startDate.HasValue)
                query = query.Where(a => a.CreatedDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(a => a.CreatedDate <= endDate.Value);

            if (!string.IsNullOrEmpty(actionFilter))
                query = query.Where(a => a.Action.Contains(actionFilter));

            if (!string.IsNullOrEmpty(entityTypeFilter))
                query = query.Where(a => a.EntityType == entityTypeFilter);

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var logs = await query
                .OrderByDescending(a => a.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AuditLogItem
                {
                    AuditLogID = a.AuditLogID,
                    AdminName = a.Admin != null ? a.Admin.FullName : "Unknown",
                    Action = a.Action,
                    EntityType = a.EntityType,
                    EntityID = a.EntityID,
                    Details = a.Details,
                    IPAddress = a.IPAddress,
                    CreatedDate = a.CreatedDate
                })
                .ToListAsync();

            return new AuditLogViewModel
            {
                AuditLogs = logs,
                StartDate = startDate,
                EndDate = endDate,
                ActionFilter = actionFilter,
                EntityTypeFilter = entityTypeFilter,
                CurrentPage = page,
                TotalPages = totalPages
            };
        }
    }
}






