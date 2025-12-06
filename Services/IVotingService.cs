using EVotingSystem.Models.Entities;
using EVotingSystem.Models.ViewModels;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Interface for voting operations
    /// </summary>
    public interface IVotingService
    {
        Task<List<Election>> GetActiveElectionsForStudentAsync(int studentId);
        Task<bool> HasStudentVotedAsync(int studentId, int electionId);
        Task<(bool Success, string Message)> CastVoteAsync(int studentId, int electionId, int candidateId, string? deviceType = null);
        Task<Election?> GetElectionByIdAsync(int electionId);
        Task<List<Candidate>> GetCandidatesForElectionAsync(int electionId);
        Task<bool> IsElectionOpenAsync(int electionId);
        Task<Student?> GetStudentByIdAsync(int studentId);
        Task<int> GetStudentVoteCountAsync(int studentId);
        Task<List<ParticipationRecord>> GetParticipationHistoryAsync(int studentId);
        Task UpdateStudentAsync(Student student);
    }
}


