using EVotingSystem.Models.Entities;
using EVotingSystem.Models.ViewModels;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Interface for election management
    /// </summary>
    public interface IElectionService
    {
        Task<List<Election>> GetAllElectionsAsync();
        Task<Election?> GetElectionByIdAsync(int electionId);
        Task<(bool Success, string Message)> CreateElectionAsync(ElectionViewModel model, int adminId);
        Task<(bool Success, string Message)> UpdateElectionAsync(ElectionViewModel model);
        Task<(bool Success, string Message)> ToggleElectionStatusAsync(int electionId);
        Task<(bool Success, string Message)> DeleteElectionAsync(int electionId);
        Task<int> GetElectionVoteCountAsync(int electionId);
        Task<AdminDashboardViewModel> GetDashboardDataAsync();
    }
}






