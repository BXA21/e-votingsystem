using EVotingSystem.Models.Entities;
using EVotingSystem.Models.ViewModels;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Interface for authentication services
    /// </summary>
    public interface IAuthService
    {
        // Student authentication
        Task<(bool Success, Student? Student, string Message)> RegisterStudentAsync(RegisterViewModel model);
        Task<(bool Success, Student? Student, string Message)> LoginStudentAsync(LoginViewModel model);
        
        // Admin authentication
        Task<(bool Success, Admin? Admin, string Message)> LoginAdminAsync(AdminLoginViewModel model);
        
        // Password management
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
        
        // Session helpers
        void SetStudentSession(int studentId, string studentName, string studentNumber);
        void SetAdminSession(int adminId, string adminName, string role);
        void ClearSession();
        int? GetCurrentStudentId();
        int? GetCurrentAdminId();
        bool IsStudentLoggedIn();
        bool IsAdminLoggedIn();
        string? GetCurrentUserName();
    }
}






