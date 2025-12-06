using EVotingSystem.Data;
using EVotingSystem.Models.Entities;
using EVotingSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Implementation of election management
    /// </summary>
    public class ElectionService : IElectionService
    {
        private readonly ApplicationDbContext _context;

        public ElectionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Election>> GetAllElectionsAsync()
        {
            return await _context.Elections
                .Include(e => e.Candidates)
                .Include(e => e.Votes)
                .OrderByDescending(e => e.CreatedDate)
                .ToListAsync();
        }

        public async Task<Election?> GetElectionByIdAsync(int electionId)
        {
            return await _context.Elections
                .Include(e => e.Candidates)
                .Include(e => e.Votes)
                .FirstOrDefaultAsync(e => e.ElectionID == electionId);
        }

        public async Task<(bool Success, string Message)> CreateElectionAsync(ElectionViewModel model, int adminId)
        {
            if (model.EndDateTime <= model.StartDateTime)
            {
                return (false, "End date/time must be after start date/time.");
            }

            var election = new Election
            {
                Title = model.Title,
                Description = model.Description,
                StartDateTime = model.StartDateTime,
                EndDateTime = model.EndDateTime,
                IsActive = model.IsActive,
                CreatedByAdminID = adminId,
                CreatedDate = DateTime.Now
            };

            _context.Elections.Add(election);
            await _context.SaveChangesAsync();

            return (true, "Election created successfully!");
        }

        public async Task<(bool Success, string Message)> UpdateElectionAsync(ElectionViewModel model)
        {
            if (!model.ElectionID.HasValue)
            {
                return (false, "Invalid election ID.");
            }

            var election = await _context.Elections.FindAsync(model.ElectionID.Value);
            if (election == null)
            {
                return (false, "Election not found.");
            }

            if (model.EndDateTime <= model.StartDateTime)
            {
                return (false, "End date/time must be after start date/time.");
            }

            election.Title = model.Title;
            election.Description = model.Description;
            election.StartDateTime = model.StartDateTime;
            election.EndDateTime = model.EndDateTime;
            election.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            return (true, "Election updated successfully!");
        }

        public async Task<(bool Success, string Message)> ToggleElectionStatusAsync(int electionId)
        {
            var election = await _context.Elections.FindAsync(electionId);
            if (election == null)
            {
                return (false, "Election not found.");
            }

            election.IsActive = !election.IsActive;
            await _context.SaveChangesAsync();

            var status = election.IsActive ? "activated" : "deactivated";
            return (true, $"Election {status} successfully!");
        }

        public async Task<(bool Success, string Message)> DeleteElectionAsync(int electionId)
        {
            var election = await _context.Elections
                .Include(e => e.Votes)
                .FirstOrDefaultAsync(e => e.ElectionID == electionId);

            if (election == null)
            {
                return (false, "Election not found.");
            }

            // Check if election has votes
            if (election.Votes.Any())
            {
                return (false, "Cannot delete an election that has received votes. Consider deactivating it instead.");
            }

            _context.Elections.Remove(election);
            await _context.SaveChangesAsync();

            return (true, "Election deleted successfully!");
        }

        public async Task<int> GetElectionVoteCountAsync(int electionId)
        {
            return await _context.Votes.CountAsync(v => v.ElectionID == electionId);
        }

        public async Task<AdminDashboardViewModel> GetDashboardDataAsync()
        {
            var now = DateTime.Now;
            var today = now.Date;

            var totalElections = await _context.Elections.CountAsync();
            var activeElections = await _context.Elections
                .CountAsync(e => e.IsActive && e.StartDateTime <= now && e.EndDateTime >= now);
            var totalStudents = await _context.Students.CountAsync(s => s.IsActive);
            var totalVotesOverall = await _context.Votes.CountAsync();
            var totalVotesToday = await _context.Votes
                .CountAsync(v => v.TimeStamp >= today && v.TimeStamp < today.AddDays(1));

            var mobileVotes = await _context.Votes
                .CountAsync(v => v.DeviceType == "Mobile");
            var desktopVotes = await _context.Votes
                .CountAsync(v => v.DeviceType == "Desktop");

            var recentElections = await _context.Elections
                .OrderByDescending(e => e.CreatedDate)
                .Take(5)
                .Select(e => new RecentElectionSummary
                {
                    ElectionID = e.ElectionID,
                    Title = e.Title,
                    Status = now < e.StartDateTime ? "Upcoming" :
                             now > e.EndDateTime ? "Ended" : "Active",
                    TotalVotes = e.Votes.Count,
                    StartDateTime = e.StartDateTime,
                    EndDateTime = e.EndDateTime
                })
                .ToListAsync();

            return new AdminDashboardViewModel
            {
                TotalElections = totalElections,
                ActiveElections = activeElections,
                TotalStudents = totalStudents,
                TotalVotesOverall = totalVotesOverall,
                TotalVotesToday = totalVotesToday,
                MobileVotes = mobileVotes,
                DesktopVotes = desktopVotes,
                RecentElections = recentElections
            };
        }
    }
}


