namespace EVotingSystem.Models.ViewModels
{
    public class StudentManagementViewModel
    {
        public List<StudentListItem> Students { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? DepartmentFilter { get; set; }
        public bool? IsActiveFilter { get; set; }
    }

    public class StudentListItem
    {
        public int StudentID { get; set; }
        public string StudentNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Department { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int TotalVotes { get; set; }
    }

    public class ResetPasswordResult
    {
        public bool Success { get; set; }
        public string? TemporaryPassword { get; set; }
        public string? Message { get; set; }
    }
}






