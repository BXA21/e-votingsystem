using EVotingSystem.Data;
using EVotingSystem.Models.Entities;
using EVotingSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Implementation of candidate management
    /// </summary>
    public class CandidateService : ICandidateService
    {
        private readonly ApplicationDbContext _context;

        public CandidateService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Candidate>> GetCandidatesByElectionAsync(int electionId)
        {
            return await _context.Candidates
                .Where(c => c.ElectionID == electionId)
                .Include(c => c.Votes)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.FullName)
                .ToListAsync();
        }

        public async Task<Candidate?> GetCandidateByIdAsync(int candidateId)
        {
            return await _context.Candidates
                .Include(c => c.Election)
                .Include(c => c.Votes)
                .FirstOrDefaultAsync(c => c.CandidateID == candidateId);
        }

        public async Task<(bool Success, string Message)> CreateCandidateAsync(CandidateViewModel model)
        {
            // Verify election exists
            var election = await _context.Elections.FindAsync(model.ElectionID);
            if (election == null)
            {
                return (false, "Election not found.");
            }

            var candidate = new Candidate
            {
                ElectionID = model.ElectionID,
                FullName = model.FullName,
                Position = model.Position,
                Description = model.Description,
                PhotoPath = model.ExistingPhotoPath, // Set by controller after file upload
                DisplayOrder = model.DisplayOrder,
                CreatedDate = DateTime.Now
            };

            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();

            return (true, "Candidate added successfully!");
        }

        public async Task<(bool Success, string Message)> UpdateCandidateAsync(CandidateViewModel model)
        {
            if (!model.CandidateID.HasValue)
            {
                return (false, "Invalid candidate ID.");
            }

            var candidate = await _context.Candidates.FindAsync(model.CandidateID.Value);
            if (candidate == null)
            {
                return (false, "Candidate not found.");
            }

            candidate.FullName = model.FullName;
            candidate.Position = model.Position;
            candidate.Description = model.Description;
            candidate.DisplayOrder = model.DisplayOrder;

            // Update photo path if provided
            if (!string.IsNullOrEmpty(model.ExistingPhotoPath))
            {
                candidate.PhotoPath = model.ExistingPhotoPath;
            }

            await _context.SaveChangesAsync();

            return (true, "Candidate updated successfully!");
        }

        public async Task<(bool Success, string Message)> DeleteCandidateAsync(int candidateId)
        {
            var candidate = await _context.Candidates
                .Include(c => c.Votes)
                .Include(c => c.Election)
                .FirstOrDefaultAsync(c => c.CandidateID == candidateId);

            if (candidate == null)
            {
                return (false, "Candidate not found.");
            }

            // Check if election has started and has votes
            var now = DateTime.Now;
            if (candidate.Election.StartDateTime <= now && candidate.Votes.Any())
            {
                return (false, "Cannot delete a candidate from an active election that has received votes.");
            }

            _context.Candidates.Remove(candidate);
            await _context.SaveChangesAsync();

            return (true, "Candidate deleted successfully!");
        }
    }
}






