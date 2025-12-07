using EVotingSystem.Data;
using EVotingSystem.Models.ViewModels;
using EVotingSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Controllers
{
    /// <summary>
    /// Controller for admin panel features
    /// </summary>
    public class AdminController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IElectionService _electionService;
        private readonly ICandidateService _candidateService;
        private readonly IFileUploadService _fileUploadService;
        private readonly IResultsService _resultsService;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly bool _mockMode;

        public AdminController(
            IAuthService authService,
            IElectionService electionService,
            ICandidateService candidateService,
            IFileUploadService fileUploadService,
            IResultsService resultsService,
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _authService = authService;
            _electionService = electionService;
            _candidateService = candidateService;
            _fileUploadService = fileUploadService;
            _resultsService = resultsService;
            _context = context;
            _configuration = configuration;
            _mockMode = configuration.GetValue<bool>("MockMode", false);
        }

        // Middleware to check if admin is logged in
        private IActionResult? CheckAdminAuth()
        {
            // Bypass authentication in mock mode - frontend handles auth via localStorage
            if (_mockMode)
            {
                return null;
            }
            
            if (!_authService.IsAdminLoggedIn())
            {
                return RedirectToAction(nameof(Login));
            }
            return null;
        }

        // GET: Admin/Login
        [HttpGet]
        public IActionResult Login()
        {
            if (_authService.IsAdminLoggedIn())
            {
                return RedirectToAction(nameof(Dashboard));
            }

            return View();
        }

        // POST: Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(AdminLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, admin, message) = await _authService.LoginAdminAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", message);
                return View(model);
            }

            _authService.SetAdminSession(admin!.AdminID, admin.FullName, admin.Role);

            TempData["SuccessMessage"] = $"Welcome, {admin.FullName}!";
            return RedirectToAction(nameof(Dashboard));
        }

        // POST: Admin/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            _authService.ClearSession();
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction(nameof(Login));
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty data - JavaScript will populate from localStorage
            if (_mockMode)
            {
                var emptyDashboardData = new EVotingSystem.Models.ViewModels.AdminDashboardViewModel
                {
                    TotalElections = 0,
                    ActiveElections = 0,
                    TotalStudents = 0,
                    TotalVotesOverall = 0,
                    TotalVotesToday = 0,
                    MobileVotes = 0,
                    DesktopVotes = 0,
                    RecentElections = new List<EVotingSystem.Models.ViewModels.RecentElectionSummary>()
                };
                ViewBag.AdminName = "Admin";
                return View(emptyDashboardData);
            }

            var dashboardData = await _electionService.GetDashboardDataAsync();
            ViewBag.AdminName = _authService.GetCurrentUserName();
            
            return View(dashboardData);
        }

        #region Elections Management

        // GET: Admin/Elections
        public async Task<IActionResult> Elections()
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty list - JavaScript will populate from localStorage
            if (_mockMode)
            {
                return View(new List<EVotingSystem.Models.Entities.Election>());
            }

            var elections = await _electionService.GetAllElectionsAsync();
            return View(elections);
        }

        // GET: Admin/CreateElection
        [HttpGet]
        public IActionResult CreateElection()
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            return View(new ElectionViewModel());
        }

        // POST: Admin/CreateElection
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateElection(ElectionViewModel model)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!model.IsValid())
            {
                ModelState.AddModelError("", "End date/time must be after start date/time.");
                return View(model);
            }

            var adminId = _authService.GetCurrentAdminId()!.Value;
            var (success, message) = await _electionService.CreateElectionAsync(model, adminId);

            if (!success)
            {
                ModelState.AddModelError("", message);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Elections));
        }

        // GET: Admin/EditElection/{id}
        [HttpGet]
        public async Task<IActionResult> EditElection(int id)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty model - JavaScript will populate from localStorage
            if (_mockMode)
            {
                return View(new ElectionViewModel { ElectionID = id });
            }

            var election = await _electionService.GetElectionByIdAsync(id);
            if (election == null)
            {
                TempData["ErrorMessage"] = "Election not found.";
                return RedirectToAction(nameof(Elections));
            }

            var model = new ElectionViewModel
            {
                ElectionID = election.ElectionID,
                Title = election.Title,
                Description = election.Description,
                StartDateTime = election.StartDateTime,
                EndDateTime = election.EndDateTime,
                IsActive = election.IsActive
            };

            return View(model);
        }

        // POST: Admin/EditElection
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditElection(ElectionViewModel model)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!model.IsValid())
            {
                ModelState.AddModelError("", "End date/time must be after start date/time.");
                return View(model);
            }

            var (success, message) = await _electionService.UpdateElectionAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", message);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Elections));
        }

        // POST: Admin/ToggleElectionStatus/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleElectionStatus(int id)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            var (success, message) = await _electionService.ToggleElectionStatusAsync(id);

            TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
            return RedirectToAction(nameof(Elections));
        }

        // POST: Admin/DeleteElection/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteElection(int id)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            var (success, message) = await _electionService.DeleteElectionAsync(id);

            TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
            return RedirectToAction(nameof(Elections));
        }

        #endregion

        #region Candidates Management

        // GET: Admin/Candidates/{electionId}
        public async Task<IActionResult> Candidates(int electionId)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty list - JavaScript will populate from localStorage
            if (_mockMode)
            {
                ViewBag.Election = new { ElectionID = electionId, Title = "" };
                ViewBag.ElectionId = electionId;
                return View(new List<EVotingSystem.Models.Entities.Candidate>());
            }

            var election = await _electionService.GetElectionByIdAsync(electionId);
            if (election == null)
            {
                TempData["ErrorMessage"] = "Election not found.";
                return RedirectToAction(nameof(Elections));
            }

            var candidates = await _candidateService.GetCandidatesByElectionAsync(electionId);

            ViewBag.Election = election;
            return View(candidates);
        }

        // GET: Admin/CreateCandidate/{electionId}
        [HttpGet]
        public async Task<IActionResult> CreateCandidate(int electionId)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty model - JavaScript will populate from localStorage
            if (_mockMode)
            {
                var model = new CandidateViewModel
                {
                    ElectionID = electionId,
                    ElectionTitle = "" // JS will populate this
                };
                return View(model);
            }

            var election = await _electionService.GetElectionByIdAsync(electionId);
            if (election == null)
            {
                TempData["ErrorMessage"] = "Election not found.";
                return RedirectToAction(nameof(Elections));
            }

            var modelReal = new CandidateViewModel
            {
                ElectionID = electionId,
                ElectionTitle = election.Title
            };

            return View(modelReal);
        }

        // POST: Admin/CreateCandidate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCandidate(CandidateViewModel model)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Handle photo upload
            if (model.PhotoFile != null)
            {
                var (uploadSuccess, filePath, uploadMessage) = await _fileUploadService.UploadCandidatePhotoAsync(model.PhotoFile);
                if (!uploadSuccess)
                {
                    ModelState.AddModelError("PhotoFile", uploadMessage);
                    return View(model);
                }
                model.ExistingPhotoPath = filePath;
            }

            var (success, message) = await _candidateService.CreateCandidateAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", message);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Candidates), new { electionId = model.ElectionID });
        }

        // GET: Admin/EditCandidate/{id}
        [HttpGet]
        public async Task<IActionResult> EditCandidate(int id)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            var candidate = await _candidateService.GetCandidateByIdAsync(id);
            if (candidate == null)
            {
                TempData["ErrorMessage"] = "Candidate not found.";
                return RedirectToAction(nameof(Elections));
            }

            var model = new CandidateViewModel
            {
                CandidateID = candidate.CandidateID,
                ElectionID = candidate.ElectionID,
                FullName = candidate.FullName,
                Position = candidate.Position,
                Description = candidate.Description,
                DisplayOrder = candidate.DisplayOrder,
                ExistingPhotoPath = candidate.PhotoPath,
                ElectionTitle = candidate.Election.Title
            };

            return View(model);
        }

        // POST: Admin/EditCandidate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCandidate(CandidateViewModel model)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Handle photo upload
            if (model.PhotoFile != null)
            {
                var (uploadSuccess, filePath, uploadMessage) = await _fileUploadService.UploadCandidatePhotoAsync(model.PhotoFile);
                if (!uploadSuccess)
                {
                    ModelState.AddModelError("PhotoFile", uploadMessage);
                    return View(model);
                }

                // Delete old photo if exists
                if (!string.IsNullOrEmpty(model.ExistingPhotoPath))
                {
                    _fileUploadService.DeleteFile(model.ExistingPhotoPath);
                }

                model.ExistingPhotoPath = filePath;
            }

            var (success, message) = await _candidateService.UpdateCandidateAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", message);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Candidates), new { electionId = model.ElectionID });
        }

        // POST: Admin/DeleteCandidate/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCandidate(int id, int electionId)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            // Get candidate to delete photo
            var candidate = await _candidateService.GetCandidateByIdAsync(id);
            
            var (success, message) = await _candidateService.DeleteCandidateAsync(id);

            if (success && candidate != null && !string.IsNullOrEmpty(candidate.PhotoPath))
            {
                _fileUploadService.DeleteFile(candidate.PhotoPath);
            }

            TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
            return RedirectToAction(nameof(Candidates), new { electionId });
        }

        #endregion

        #region Results & Analytics

        // GET: Admin/Results/{electionId}
        public async Task<IActionResult> Results(int electionId)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty model - JavaScript will populate from localStorage
            if (_mockMode)
            {
                var emptyResults = new ElectionResultViewModel
                {
                    ElectionID = electionId,
                    ElectionTitle = "",
                    TotalRegisteredStudents = 0,
                    TotalVotesCast = 0,
                    TurnoutPercentage = 0,
                    CandidateResults = new List<CandidateResult>(),
                    VotingTrend = new List<VotingTrendData>()
                };
                return View(emptyResults);
            }

            try
            {
                var results = await _resultsService.GetElectionResultsAsync(electionId);
                return View(results);
            }
            catch (ArgumentException)
            {
                TempData["ErrorMessage"] = "Election not found.";
                return RedirectToAction(nameof(Elections));
            }
        }

        // GET: Admin/VoterParticipation/{electionId}
        public async Task<IActionResult> VoterParticipation(int electionId)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            var election = await _electionService.GetElectionByIdAsync(electionId);
            if (election == null)
            {
                TempData["ErrorMessage"] = "Election not found.";
                return RedirectToAction(nameof(Elections));
            }

            var participation = await _resultsService.GetVoterParticipationAsync(electionId);

            ViewBag.Election = election;
            return View(participation);
        }

        // GET: Admin/ExportResults/{electionId}
        public async Task<IActionResult> ExportResults(int electionId)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            try
            {
                var csvData = await _resultsService.ExportResultsToCsvAsync(electionId);
                var election = await _electionService.GetElectionByIdAsync(electionId);
                
                var fileName = $"Election_Results_{election?.Title.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.csv";
                
                return File(csvData, "text/csv", fileName);
            }
            catch (ArgumentException)
            {
                TempData["ErrorMessage"] = "Election not found.";
                return RedirectToAction(nameof(Elections));
            }
        }

        #endregion

        #region Change Password

        // GET: Admin/ChangePassword
        [HttpGet]
        public IActionResult ChangePassword()
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            return View();
        }

        // POST: Admin/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var adminId = _authService.GetCurrentAdminId();
            if (!adminId.HasValue)
            {
                return RedirectToAction(nameof(Login));
            }

            var admin = await _context.Admins.FindAsync(adminId.Value);
            if (admin == null)
            {
                return RedirectToAction(nameof(Login));
            }

            // Verify current password
            if (!_authService.VerifyPassword(model.CurrentPassword, admin.PasswordHash))
            {
                ModelState.AddModelError("CurrentPassword", "Current password is incorrect.");
                return View(model);
            }

            // Update password
            admin.PasswordHash = _authService.HashPassword(model.NewPassword);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Password changed successfully!";
            return RedirectToAction(nameof(Dashboard));
        }

        #endregion

        #region Student Management

        // GET: Admin/Students
        public async Task<IActionResult> Students(string? searchTerm, string? departmentFilter, bool? isActiveFilter)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty list - JavaScript will populate from localStorage
            if (_mockMode)
            {
                var emptyViewModel = new StudentManagementViewModel
                {
                    Students = new List<StudentListItem>(),
                    SearchTerm = searchTerm,
                    DepartmentFilter = departmentFilter,
                    IsActiveFilter = isActiveFilter
                };
                ViewBag.Departments = new List<string>();
                return View(emptyViewModel);
            }

            var query = _context.Students.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(s => s.FullName.Contains(searchTerm) || 
                                         s.StudentNumber.Contains(searchTerm) || 
                                         s.Email.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(departmentFilter))
            {
                query = query.Where(s => s.Department == departmentFilter);
            }

            if (isActiveFilter.HasValue)
            {
                query = query.Where(s => s.IsActive == isActiveFilter.Value);
            }

            var students = await query
                .Select(s => new StudentListItem
                {
                    StudentID = s.StudentID,
                    StudentNumber = s.StudentNumber,
                    FullName = s.FullName,
                    Email = s.Email,
                    Department = s.Department,
                    IsActive = s.IsActive,
                    LastLoginDate = s.LastLoginDate,
                    TotalVotes = s.Votes.Count
                })
                .OrderBy(s => s.FullName)
                .ToListAsync();

            var viewModel = new StudentManagementViewModel
            {
                Students = students,
                SearchTerm = searchTerm,
                DepartmentFilter = departmentFilter,
                IsActiveFilter = isActiveFilter
            };

            ViewBag.Departments = await _context.Students
                .Where(s => !string.IsNullOrEmpty(s.Department))
                .Select(s => s.Department!)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            return View(viewModel);
        }

        // POST: Admin/ToggleStudentStatus/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStudentStatus(int id)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Students));
            }

            student.IsActive = !student.IsActive;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Student account {(student.IsActive ? "activated" : "deactivated")} successfully.";
            return RedirectToAction(nameof(Students));
        }

        // POST: Admin/ResetStudentPassword/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetStudentPassword(int id)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Students));
            }

            // Generate temporary password
            var tempPassword = Guid.NewGuid().ToString("N").Substring(0, 8);
            student.PasswordHash = _authService.HashPassword(tempPassword);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Password reset successfully. Temporary password: {tempPassword}";
            return RedirectToAction(nameof(Students));
        }

        #endregion

        #region Department Analytics

        // GET: Admin/DepartmentAnalytics/{electionId}
        public async Task<IActionResult> DepartmentAnalytics(int electionId)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            var election = await _electionService.GetElectionByIdAsync(electionId);
            if (election == null)
            {
                TempData["ErrorMessage"] = "Election not found.";
                return RedirectToAction(nameof(Elections));
            }

            var totalRegistered = await _context.Students.CountAsync(s => s.IsActive);
            var totalVoted = await _context.Votes.CountAsync(v => v.ElectionID == electionId);

            var departmentStats = await _context.Students
                .Where(s => s.IsActive && !string.IsNullOrEmpty(s.Department))
                .GroupBy(s => s.Department!)
                .Select(g => new DepartmentStatistic
                {
                    Department = g.Key,
                    RegisteredCount = g.Count(),
                    VotedCount = g.Count(s => s.Votes.Any(v => v.ElectionID == electionId)),
                    TurnoutPercentage = g.Count() > 0 ? 
                        (double)g.Count(s => s.Votes.Any(v => v.ElectionID == electionId)) / g.Count() * 100 : 0
                })
                .OrderByDescending(d => d.TurnoutPercentage)
                .ToListAsync();

            var viewModel = new DepartmentAnalyticsViewModel
            {
                ElectionID = electionId,
                ElectionTitle = election.Title,
                DepartmentStats = departmentStats,
                TotalRegistered = totalRegistered,
                TotalVoted = totalVoted,
                OverallTurnout = totalRegistered > 0 ? (double)totalVoted / totalRegistered * 100 : 0
            };

            return View(viewModel);
        }

        #endregion

        #region Audit Logs

        // GET: Admin/AuditLogs
        public async Task<IActionResult> AuditLogs(DateTime? startDate, DateTime? endDate, string? actionFilter, string? entityTypeFilter, int page = 1)
        {
            var authCheck = CheckAdminAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty model - JavaScript will populate from localStorage
            if (_mockMode)
            {
                var emptyViewModel = new AuditLogViewModel
                {
                    AuditLogs = new List<AuditLogItem>(),
                    StartDate = startDate,
                    EndDate = endDate,
                    ActionFilter = actionFilter,
                    EntityTypeFilter = entityTypeFilter,
                    CurrentPage = page,
                    TotalPages = 1
                };
                return View(emptyViewModel);
            }

            var auditLogService = HttpContext.RequestServices.GetRequiredService<IAuditLogService>();
            var viewModel = await auditLogService.GetAuditLogsAsync(startDate, endDate, actionFilter, entityTypeFilter, page, 50);

            viewModel.StartDate = startDate;
            viewModel.EndDate = endDate;
            viewModel.ActionFilter = actionFilter;
            viewModel.EntityTypeFilter = entityTypeFilter;

            return View(viewModel);
        }

        #endregion
    }
}

