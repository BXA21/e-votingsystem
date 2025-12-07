using EVotingSystem.Models.ViewModels;
using EVotingSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace EVotingSystem.Controllers
{
    /// <summary>
    /// Controller for student registration and authentication
    /// </summary>
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _configuration;
        private readonly bool _mockMode;

        public AccountController(IAuthService authService, IConfiguration configuration)
        {
            _authService = authService;
            _configuration = configuration;
            _mockMode = configuration.GetValue<bool>("MockMode", false);
        }

        // GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            // In mock mode, don't redirect - let frontend handle session
            if (!_mockMode && _authService.IsStudentLoggedIn())
            {
                return RedirectToAction("Dashboard", "Student");
            }

            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, student, message) = await _authService.RegisterStudentAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", message);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Login));
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // In mock mode, don't redirect - let frontend handle session
            if (!_mockMode && _authService.IsStudentLoggedIn())
            {
                return RedirectToAction("Dashboard", "Student");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (success, student, message) = await _authService.LoginStudentAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", message);
                return View(model);
            }

            // Set session
            _authService.SetStudentSession(student!.StudentID, student.FullName, student.StudentNumber);

            TempData["SuccessMessage"] = $"Welcome back, {student.FullName}!";

            // Redirect to return URL or dashboard
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Dashboard", "Student");
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            _authService.ClearSession();
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home");
        }
    }
}





