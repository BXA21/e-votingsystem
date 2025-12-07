using EVotingSystem.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace EVotingSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for voting page
    /// </summary>
    public class VoteViewModel
    {
        public Election Election { get; set; } = null!;

        public List<Candidate> Candidates { get; set; } = new();

        [Required(ErrorMessage = "Please select a candidate")]
        [Display(Name = "Selected Candidate")]
        public int SelectedCandidateID { get; set; }

        public bool HasAlreadyVoted { get; set; }

        public bool IsElectionOpen { get; set; }
    }
}






