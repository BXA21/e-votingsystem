namespace EVotingSystem.Models.ViewModels
{
    public class DepartmentAnalyticsViewModel
    {
        public int ElectionID { get; set; }
        public string ElectionTitle { get; set; } = string.Empty;
        public List<DepartmentStatistic> DepartmentStats { get; set; } = new();
        public int TotalRegistered { get; set; }
        public int TotalVoted { get; set; }
        public double OverallTurnout { get; set; }
    }

    public class DepartmentStatistic
    {
        public string Department { get; set; } = string.Empty;
        public int RegisteredCount { get; set; }
        public int VotedCount { get; set; }
        public double TurnoutPercentage { get; set; }
    }
}






