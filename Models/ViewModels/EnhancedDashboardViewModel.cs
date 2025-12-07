using System.ComponentModel.DataAnnotations;

namespace EVotingSystem.Models.ViewModels
{
    public class EnhancedAdminDashboardViewModel
    {
        public int TotalElections { get; set; }
        public int ActiveElections { get; set; }
        public int TotalStudents { get; set; }
        public int TotalVotesOverall { get; set; }
        public double AverageTurnout { get; set; }
        public List<ElectionVoteCount> ActiveElectionVotes { get; set; } = new();
        public DeviceUsageStats DeviceStats { get; set; } = new();
        public List<RecentActivityItem> RecentActivities { get; set; } = new();
    }

    public class ElectionVoteCount
    {
        public string ElectionTitle { get; set; } = string.Empty;
        public int VoteCount { get; set; }
        public int TotalStudents { get; set; }
        public double TurnoutPercent { get; set; }
    }

    public class DeviceUsageStats
    {
        public int MobileVotes { get; set; }
        public int DesktopVotes { get; set; }
        public int TotalVotes { get; set; }
        public double MobilePercent { get; set; }
        public double DesktopPercent { get; set; }
    }

    public class RecentActivityItem
    {
        public string Action { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Details { get; set; } = string.Empty;
    }

    public class CategorizedElectionsViewModel
    {
        public List<ElectionViewModel> UpcomingElections { get; set; } = new();
        public List<ElectionViewModel> ActiveElections { get; set; } = new();
        public List<ElectionViewModel> PastElections { get; set; } = new();
    }
}






