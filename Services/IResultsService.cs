using EVotingSystem.Models.ViewModels;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Interface for election results and analytics
    /// </summary>
    public interface IResultsService
    {
        Task<ElectionResultViewModel> GetElectionResultsAsync(int electionId);
        Task<List<VoterParticipation>> GetVoterParticipationAsync(int electionId);
        Task<byte[]> ExportResultsToCsvAsync(int electionId);
    }

    public class VoterParticipation
    {
        public string StudentNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ParticipationStatus { get; set; } = string.Empty;
        public DateTime? VotedAt { get; set; }
    }
}






