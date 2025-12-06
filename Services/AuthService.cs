using EVotingSystem.Data;
using EVotingSystem.Models.Entities;
using EVotingSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Implementation of authentication services
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

        public async Task<(bool Success, Student? Student, string Message)> RegisterStudentAsync(RegisterViewModel model)
        {
            // Check if student number already exists
            if (await _context.Students.AnyAsync(s => s.StudentNumber == model.StudentNumber))
            {
                return (false, null, "A student with this Student Number already exists.");
            }

            // Check if email already exists
            if (await _context.Students.AnyAsync(s => s.Email == model.Email))
            {
                return (false, null, "A student with this Email already exists.");
            }

            // Create new student
            var student = new Student
            {
                StudentNumber = model.StudentNumber,
                FullName = model.FullName,
                Email = model.Email,
                Department = model.Department,
                PasswordHash = HashPassword(model.Password),
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return (true, student, "Registration successful! You can now login.");
        }

        public async Task<(bool Success, Student? Student, string Message)> LoginStudentAsync(LoginViewModel model)
        {
            // Find student by student number or email
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentNumber == model.LoginIdentifier || s.Email == model.LoginIdentifier);

            if (student == null)
            {
                return (false, null, "Invalid Student Number/Email or Password.");
            }

            if (!student.IsActive)
            {
                return (false, null, "Your account has been deactivated. Please contact administration.");
            }

            if (!VerifyPassword(model.Password, student.PasswordHash))
            {
                return (false, null, "Invalid Student Number/Email or Password.");
            }

            // Update last login date
            student.LastLoginDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return (true, student, "Login successful!");
        }

        public async Task<(bool Success, Admin? Admin, string Message)> LoginAdminAsync(AdminLoginViewModel model)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Username == model.Username);

            if (admin == null)
            {
                return (false, null, "Invalid Username or Password.");
            }

            if (!admin.IsActive)
            {
                return (false, null, "Your admin account has been deactivated.");
            }

            if (!VerifyPassword(model.Password, admin.PasswordHash))
            {
                return (false, null, "Invalid Username or Password.");
            }

            // Update last login date
            admin.LastLoginDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return (true, admin, "Admin login successful!");
        }

        public void SetStudentSession(int studentId, string studentName, string studentNumber)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.SetInt32("StudentID", studentId);
                session.SetString("StudentName", studentName);
                session.SetString("StudentNumber", studentNumber);
                session.SetString("UserType", "Student");
            }
        }

        public void SetAdminSession(int adminId, string adminName, string role)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.SetInt32("AdminID", adminId);
                session.SetString("AdminName", adminName);
                session.SetString("AdminRole", role);
                session.SetString("UserType", "Admin");
            }
        }

        public void ClearSession()
        {
            _httpContextAccessor.HttpContext?.Session.Clear();
        }

        public int? GetCurrentStudentId()
        {
            return _httpContextAccessor.HttpContext?.Session.GetInt32("StudentID");
        }

        public int? GetCurrentAdminId()
        {
            return _httpContextAccessor.HttpContext?.Session.GetInt32("AdminID");
        }

        public bool IsStudentLoggedIn()
        {
            var userType = _httpContextAccessor.HttpContext?.Session.GetString("UserType");
            return userType == "Student" && GetCurrentStudentId().HasValue;
        }

        public bool IsAdminLoggedIn()
        {
            var userType = _httpContextAccessor.HttpContext?.Session.GetString("UserType");
            return userType == "Admin" && GetCurrentAdminId().HasValue;
        }

        public string? GetCurrentUserName()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var userType = session?.GetString("UserType");

            if (userType == "Student")
                return session?.GetString("StudentName");
            if (userType == "Admin")
                return session?.GetString("AdminName");

            return null;
        }
    }
}


