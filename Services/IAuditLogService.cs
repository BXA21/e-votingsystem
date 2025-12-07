using EVotingSystem.Models.ViewModels;

namespace EVotingSystem.Services
{
    public interface IAuditLogService
    {
        Task LogActionAsync(string action, string entityType, int? entityID, string? details = null);
        Task<AuditLogViewModel> GetAuditLogsAsync(DateTime? startDate, DateTime? endDate, string? actionFilter, string? entityTypeFilter, int page = 1, int pageSize = 50);
    }
}






