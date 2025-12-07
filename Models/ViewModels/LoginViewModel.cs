using System.ComponentModel.DataAnnotations;

namespace EVotingSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for student login
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Student Number or Email is required")]
        [Display(Name = "Student Number or Email")]
        public string LoginIdentifier { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}






