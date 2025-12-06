using System.ComponentModel.DataAnnotations;

namespace EVotingSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for creating/editing elections
    /// </summary>
    public class ElectionViewModel
    {
        public int? ElectionID { get; set; }

        [Required(ErrorMessage = "Election title is required")]
        [Display(Name = "Election Title")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Start date and time is required")]
        [Display(Name = "Start Date & Time")]
        [DataType(DataType.DateTime)]
        public DateTime StartDateTime { get; set; } = DateTime.Now.AddDays(1);

        [Required(ErrorMessage = "End date and time is required")]
        [Display(Name = "End Date & Time")]
        [DataType(DataType.DateTime)]
        public DateTime EndDateTime { get; set; } = DateTime.Now.AddDays(8);

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        // For student dashboard
        public bool HasVoted { get; set; } = false;

        // Validation
        public bool IsValid()
        {
            return EndDateTime > StartDateTime;
        }
    }
}

