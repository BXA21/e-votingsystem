using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EVotingSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for creating/editing candidates
    /// </summary>
    public class CandidateViewModel
    {
        public int? CandidateID { get; set; }

        [Required]
        public int ElectionID { get; set; }

        [Required(ErrorMessage = "Candidate name is required")]
        [Display(Name = "Full Name")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Position is required")]
        [Display(Name = "Position")]
        [StringLength(100, ErrorMessage = "Position cannot exceed 100 characters")]
        public string Position { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; } = 0;

        [Display(Name = "Photo")]
        [DataType(DataType.Upload)]
        public IFormFile? PhotoFile { get; set; }

        public string? ExistingPhotoPath { get; set; }

        public string? ElectionTitle { get; set; }
    }
}






