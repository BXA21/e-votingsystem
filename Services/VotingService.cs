using EVotingSystem.Data;
using EVotingSystem.Models.Entities;
using EVotingSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using EVotingSystem.Helpers;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Implementation of voting operations
    /// </summary>
    public class VotingService : IVotingService
    {
        private readonly ApplicationDbContext _context;

        public VotingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Election>> GetActiveElectionsForStudentAsync(int studentId)
        {
            var now = DateTime.Now;
            
            // Show ALL active elections: current, upcoming, and recently ended
            // Students should see what elections are available
            var elections = await _context.Elections
                .Where(e => e.IsActive && e.EndDateTime >= now) // Show if active and not yet ended
                .OrderBy(e => e.StartDateTime)
                .ToListAsync();

            return elections;
        }

        public async Task<bool> HasStudentVotedAsync(int studentId, int electionId)
        {
            return await _context.Votes
                .AnyAsync(v => v.StudentID == studentId && v.ElectionID == electionId);
        }

        public async Task<(bool Success, string Message)> CastVoteAsync(int studentId, int electionId, int candidateId, string? deviceType = null)
        {
            // Check if election exists and is open
            var election = await _context.Elections.FindAsync(electionId);
            if (election == null)
            {
                return (false, "Election not found.");
            }

            if (!election.IsOpen)
            {
                return (false, "This election is not currently open for voting.");
            }

            // Check if student has already voted
            if (await HasStudentVotedAsync(studentId, electionId))
            {
                return (false, "You have already voted in this election.");
            }

            // Check if candidate exists and belongs to this election
            var candidate = await _context.Candidates
                .FirstOrDefaultAsync(c => c.CandidateID == candidateId && c.ElectionID == electionId);

            if (candidate == null)
            {
                return (false, "Invalid candidate selection.");
            }

            // Create vote record with device type
            var vote = new Vote
            {
                ElectionID = electionId,
                StudentID = studentId,
                CandidateID = candidateId,
                TimeStamp = DateTime.Now,
                DeviceType = deviceType ?? "Unknown"
            };

            try
            {
                _context.Votes.Add(vote);
                await _context.SaveChangesAsync();
                return (true, "Your vote has been recorded successfully!");
            }
            catch (DbUpdateException)
            {
                // Handle unique constraint violation (should not happen due to previous checks)
                return (false, "An error occurred. You may have already voted.");
            }
        }

        public async Task<Election?> GetElectionByIdAsync(int electionId)
        {
            return await _context.Elections
                .Include(e => e.Candidates)
                .FirstOrDefaultAsync(e => e.ElectionID == electionId);
        }

        public async Task<List<Candidate>> GetCandidatesForElectionAsync(int electionId)
        {
            return await _context.Candidates
                .Where(c => c.ElectionID == electionId)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.FullName)
                .ToListAsync();
        }

        public async Task<bool> IsElectionOpenAsync(int electionId)
        {
            var election = await _context.Elections.FindAsync(electionId);
            return election?.IsOpen ?? false;
        }

        public async Task<Student?> GetStudentByIdAsync(int studentId)
        {
            return await _context.Students.FindAsync(studentId);
        }

        public async Task<int> GetStudentVoteCountAsync(int studentId)
        {
            return await _context.Votes.CountAsync(v => v.StudentID == studentId);
        }

        public async Task<List<ParticipationRecord>> GetParticipationHistoryAsync(int studentId)
        {
            var votes = await _context.Votes
                .Include(v => v.Election)
                .Where(v => v.StudentID == studentId)
                .OrderByDescending(v => v.TimeStamp)
                .ToListAsync();

            var now = DateTime.Now;
            return votes.Select(v => new ParticipationRecord
            {
                ElectionID = v.ElectionID,
                ElectionTitle = v.Election.Title,
                VotedDate = v.TimeStamp,
                DeviceType = v.DeviceType,
                ElectionStatus = v.Election.EndDateTime < now ? "Completed" : 
                                v.Election.StartDateTime > now ? "Upcoming" : "Active"
            }).ToList();
        }

        public async Task UpdateStudentAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }
    }
}


