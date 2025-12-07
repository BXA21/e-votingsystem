using EVotingSystem.Models.Entities;
using EVotingSystem.Models.ViewModels;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Interface for candidate management
    /// </summary>
    public interface ICandidateService
    {
        Task<List<Candidate>> GetCandidatesByElectionAsync(int electionId);
        Task<Candidate?> GetCandidateByIdAsync(int candidateId);
        Task<(bool Success, string Message)> CreateCandidateAsync(CandidateViewModel model);
        Task<(bool Success, string Message)> UpdateCandidateAsync(CandidateViewModel model);
        Task<(bool Success, string Message)> DeleteCandidateAsync(int candidateId);
    }
}






