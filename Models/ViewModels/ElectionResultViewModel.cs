namespace EVotingSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for election results and analytics
    /// </summary>
    public class ElectionResultViewModel
    {
        public int ElectionID { get; set; }
        public string ElectionTitle { get; set; } = string.Empty;
        public string? ElectionDescription { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public int TotalRegisteredStudents { get; set; }
        public int TotalVotesCast { get; set; }
        public decimal TurnoutPercentage { get; set; }

        public List<CandidateResult> CandidateResults { get; set; } = new();
        public List<VotingTrendData> VotingTrend { get; set; } = new();
    }

    public class CandidateResult
    {
        public int CandidateID { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? PhotoPath { get; set; }
        public int VotesReceived { get; set; }
        public decimal VotePercentage { get; set; }
    }

    public class VotingTrendData
    {
        public int Hour { get; set; }
        public int VoteCount { get; set; }
    }
}






