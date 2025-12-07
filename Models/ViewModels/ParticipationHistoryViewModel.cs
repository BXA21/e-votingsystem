namespace EVotingSystem.Models.ViewModels
{
    public class ParticipationHistoryViewModel
    {
        public List<ParticipationRecord> ParticipationRecords { get; set; } = new();
    }

    public class ParticipationRecord
    {
        public int ElectionID { get; set; }
        public string ElectionTitle { get; set; } = string.Empty;
        public DateTime VotedDate { get; set; }
        public string? DeviceType { get; set; }
        public string ElectionStatus { get; set; } = string.Empty;
    }
}






