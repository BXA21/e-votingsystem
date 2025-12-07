using EVotingSystem.Models.ViewModels;
using EVotingSystem.Services;
using EVotingSystem.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EVotingSystem.Controllers
{
    /// <summary>
    /// Controller for student voting features
    /// </summary>
    public class StudentController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IVotingService _votingService;
        private readonly IConfiguration _configuration;
        private readonly bool _mockMode;

        public StudentController(IAuthService authService, IVotingService votingService, IConfiguration configuration)
        {
            _authService = authService;
            _votingService = votingService;
            _configuration = configuration;
            _mockMode = configuration.GetValue<bool>("MockMode", false);
        }

        // Middleware to check if student is logged in
        private IActionResult? CheckStudentAuth()
        {
            // Bypass authentication in mock mode - frontend handles auth via localStorage
            if (_mockMode)
            {
                return null;
            }
            
            if (!_authService.IsStudentLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }
            return null;
        }

        // GET: Student/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var authCheck = CheckStudentAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty list - JavaScript will populate from localStorage
            if (_mockMode)
            {
                return View(new List<ElectionViewModel>());
            }

            var studentId = _authService.GetCurrentStudentId()!.Value;
            var allElections = await _votingService.GetActiveElectionsForStudentAsync(studentId);

            var now = DateTime.Now;
            var viewModel = new List<ElectionViewModel>();

            foreach (var election in allElections)
            {
                var hasVoted = await _votingService.HasStudentVotedAsync(studentId, election.ElectionID);
                
                viewModel.Add(new ElectionViewModel
                {
                    ElectionID = election.ElectionID,
                    Title = election.Title,
                    Description = election.Description,
                    StartDateTime = election.StartDateTime,
                    EndDateTime = election.EndDateTime,
                    IsActive = election.IsActive && election.StartDateTime <= now && election.EndDateTime >= now,
                    HasVoted = hasVoted
                });
            }

            return View(viewModel);
        }

        // GET: Student/Vote/{id}
        [HttpGet]
        public async Task<IActionResult> Vote(int id)
        {
            var authCheck = CheckStudentAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty view model - JavaScript will populate from localStorage
            if (_mockMode)
            {
                var mockElection = new EVotingSystem.Models.Entities.Election
                {
                    ElectionID = id,
                    Title = "Loading...",
                    Description = "Loading election details...",
                    StartDateTime = DateTime.Now,
                    EndDateTime = DateTime.Now.AddDays(7),
                    IsActive = true
                };
                var mockViewModel = new VoteViewModel
                {
                    Election = mockElection,
                    Candidates = new List<EVotingSystem.Models.Entities.Candidate>(),
                    HasAlreadyVoted = false,
                    IsElectionOpen = true
                };
                return View(mockViewModel);
            }

            var studentId = _authService.GetCurrentStudentId()!.Value;

            // Check if student has already voted
            var hasVoted = await _votingService.HasStudentVotedAsync(studentId, id);
            if (hasVoted)
            {
                TempData["ErrorMessage"] = "You have already voted in this election.";
                return RedirectToAction(nameof(Dashboard));
            }

            // Get election and candidates
            var election = await _votingService.GetElectionByIdAsync(id);
            if (election == null)
            {
                TempData["ErrorMessage"] = "Election not found.";
                return RedirectToAction(nameof(Dashboard));
            }

            // Check if election is open
            if (!election.IsOpen)
            {
                TempData["ErrorMessage"] = "This election is not currently open for voting.";
                return RedirectToAction(nameof(Dashboard));
            }

            var candidates = await _votingService.GetCandidatesForElectionAsync(id);
            if (!candidates.Any())
            {
                TempData["ErrorMessage"] = "No candidates available for this election.";
                return RedirectToAction(nameof(Dashboard));
            }

            var viewModel = new VoteViewModel
            {
                Election = election,
                Candidates = candidates,
                HasAlreadyVoted = false,
                IsElectionOpen = true
            };

            return View(viewModel);
        }

        // POST: Student/Vote
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vote(int electionId, int selectedCandidateId)
        {
            var authCheck = CheckStudentAuth();
            if (authCheck != null) return authCheck;

            var studentId = _authService.GetCurrentStudentId()!.Value;

            // Detect device type
            var userAgent = Request.Headers["User-Agent"].ToString();
            var deviceType = DeviceDetectionHelper.DetectDeviceType(userAgent);

            // Cast vote with device type
            var (success, message) = await _votingService.CastVoteAsync(studentId, electionId, selectedCandidateId, deviceType);

            if (!success)
            {
                TempData["ErrorMessage"] = message;
                return RedirectToAction(nameof(Vote), new { id = electionId });
            }

            // Get election and candidate details for confirmation
            var election = await _votingService.GetElectionByIdAsync(electionId);
            var candidates = await _votingService.GetCandidatesForElectionAsync(electionId);
            var selectedCandidate = candidates.FirstOrDefault(c => c.CandidateID == selectedCandidateId);

            if (election == null || selectedCandidate == null)
            {
                TempData["ErrorMessage"] = "An error occurred while processing your vote.";
                return RedirectToAction(nameof(Dashboard));
            }

            var confirmationViewModel = new VoteConfirmationViewModel
            {
                ElectionTitle = election.Title,
                CandidateName = selectedCandidate.FullName,
                CandidatePosition = selectedCandidate.Position,
                VoteTimestamp = DateTime.Now
            };

            return View("ConfirmVote", confirmationViewModel);
        }

        // GET: Student/ThankYou
        public IActionResult ThankYou()
        {
            var authCheck = CheckStudentAuth();
            if (authCheck != null) return authCheck;

            return View();
        }

        // GET: Student/Profile
        public async Task<IActionResult> Profile()
        {
            var authCheck = CheckStudentAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty model - JavaScript will populate from localStorage
            if (_mockMode)
            {
                var mockViewModel = new StudentProfileViewModel
                {
                    StudentNumber = "",
                    FullName = "",
                    Email = "",
                    Department = "",
                    LastLoginDate = DateTime.Now,
                    CreatedDate = DateTime.Now,
                    TotalVotesCast = 0
                };
                return View(mockViewModel);
            }

            var studentId = _authService.GetCurrentStudentId()!.Value;
            var student = await _votingService.GetStudentByIdAsync(studentId);

            if (student == null)
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Dashboard));
            }

            var totalVotes = await _votingService.GetStudentVoteCountAsync(studentId);

            var viewModel = new StudentProfileViewModel
            {
                StudentNumber = student.StudentNumber,
                FullName = student.FullName,
                Email = student.Email,
                Department = student.Department,
                LastLoginDate = student.LastLoginDate,
                CreatedDate = student.CreatedDate,
                TotalVotesCast = totalVotes
            };

            return View(viewModel);
        }

        // GET: Student/ParticipationHistory
        public async Task<IActionResult> ParticipationHistory()
        {
            var authCheck = CheckStudentAuth();
            if (authCheck != null) return authCheck;

            // In mock mode, return empty model - JavaScript will populate from localStorage
            if (_mockMode)
            {
                var mockViewModel = new ParticipationHistoryViewModel
                {
                    ParticipationRecords = new List<ParticipationRecord>()
                };
                return View(mockViewModel);
            }

            var studentId = _authService.GetCurrentStudentId()!.Value;
            var participationRecords = await _votingService.GetParticipationHistoryAsync(studentId);

            var viewModel = new ParticipationHistoryViewModel
            {
                ParticipationRecords = participationRecords
            };

            return View(viewModel);
        }

        // POST: Student/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UpdateProfileViewModel model)
        {
            var authCheck = CheckStudentAuth();
            if (authCheck != null) return authCheck;

            if (!ModelState.IsValid)
            {
                // Return to profile with errors
                var studentId = _authService.GetCurrentStudentId()!.Value;
                var student = await _votingService.GetStudentByIdAsync(studentId);
                if (student == null)
                {
                    TempData["ErrorMessage"] = "Student not found.";
                    return RedirectToAction(nameof(Dashboard));
                }

                var totalVotes = await _votingService.GetStudentVoteCountAsync(studentId);
                var profileModel = new StudentProfileViewModel
                {
                    StudentNumber = student.StudentNumber,
                    FullName = student.FullName,
                    Email = model.Email,
                    Department = model.Department,
                    LastLoginDate = student.LastLoginDate,
                    CreatedDate = student.CreatedDate,
                    TotalVotesCast = totalVotes
                };
                return View("Profile", profileModel);
            }

            var studentId2 = _authService.GetCurrentStudentId()!.Value;
            var studentToUpdate = await _votingService.GetStudentByIdAsync(studentId2);
            if (studentToUpdate == null)
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Profile));
            }

            studentToUpdate.Email = model.Email;
            studentToUpdate.Department = model.Department;
            await _votingService.UpdateStudentAsync(studentToUpdate);

            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction(nameof(Profile));
        }

        // POST: Student/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangeStudentPasswordViewModel model)
        {
            var authCheck = CheckStudentAuth();
            if (authCheck != null) return authCheck;

            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Profile));
            }

            var studentId = _authService.GetCurrentStudentId()!.Value;
            var student = await _votingService.GetStudentByIdAsync(studentId);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Profile));
            }

            if (!_authService.VerifyPassword(model.CurrentPassword, student.PasswordHash))
            {
                TempData["ErrorMessage"] = "Current password is incorrect.";
                return RedirectToAction(nameof(Profile));
            }

            student.PasswordHash = _authService.HashPassword(model.NewPassword);
            await _votingService.UpdateStudentAsync(student);

            TempData["SuccessMessage"] = "Password changed successfully!";
            return RedirectToAction(nameof(Profile));
        }
    }
}

