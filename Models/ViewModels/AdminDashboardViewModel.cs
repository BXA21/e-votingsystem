namespace EVotingSystem.Models.ViewModels
{
    /// <summary>
    /// ViewModel for admin dashboard
    /// </summary>
    public class AdminDashboardViewModel
    {
        public int TotalElections { get; set; }
        public int ActiveElections { get; set; }
        public int TotalStudents { get; set; }
        public int TotalVotesOverall { get; set; }
        public int TotalVotesToday { get; set; }
        public int MobileVotes { get; set; }
        public int DesktopVotes { get; set; }
        public List<RecentElectionSummary> RecentElections { get; set; } = new();
    }

    public class RecentElectionSummary
    {
        public int ElectionID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int TotalVotes { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
    }
}


