namespace EVotingSystem.Models.ViewModels
{
    public class AuditLogViewModel
    {
        public List<AuditLogItem> AuditLogs { get; set; } = new();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? ActionFilter { get; set; }
        public string? EntityTypeFilter { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
    }

    public class AuditLogItem
    {
        public int AuditLogID { get; set; }
        public string AdminName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public int? EntityID { get; set; }
        public string? Details { get; set; }
        public string? IPAddress { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}






