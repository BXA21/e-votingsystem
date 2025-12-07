namespace EVotingSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for vote confirmation page
    /// </summary>
    public class VoteConfirmationViewModel
    {
        public string ElectionTitle { get; set; } = string.Empty;
        public string CandidateName { get; set; } = string.Empty;
        public string CandidatePosition { get; set; } = string.Empty;
        public DateTime VoteTimestamp { get; set; }
    }
}






