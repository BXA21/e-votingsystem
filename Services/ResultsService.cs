using EVotingSystem.Data;
using EVotingSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Implementation of election results and analytics
    /// </summary>
    public class ResultsService : IResultsService
    {
        private readonly ApplicationDbContext _context;

        public ResultsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ElectionResultViewModel> GetElectionResultsAsync(int electionId)
        {
            var election = await _context.Elections
                .Include(e => e.Candidates)
                .ThenInclude(c => c.Votes)
                .FirstOrDefaultAsync(e => e.ElectionID == electionId);

            if (election == null)
            {
                throw new ArgumentException("Election not found");
            }

            var totalStudents = await _context.Students.CountAsync(s => s.IsActive);
            var totalVotes = await _context.Votes.CountAsync(v => v.ElectionID == electionId);
            var turnoutPercentage = totalStudents > 0 ? (decimal)totalVotes / totalStudents * 100 : 0;

            // Get candidate results
            var candidateResults = election.Candidates
                .Select(c => new CandidateResult
                {
                    CandidateID = c.CandidateID,
                    CandidateName = c.FullName,
                    Position = c.Position,
                    PhotoPath = c.PhotoPath,
                    VotesReceived = c.Votes.Count,
                    VotePercentage = totalVotes > 0 ? (decimal)c.Votes.Count / totalVotes * 100 : 0
                })
                .OrderByDescending(cr => cr.VotesReceived)
                .ToList();

            // Get voting trend (grouped by hour)
            var votingTrend = await _context.Votes
                .Where(v => v.ElectionID == electionId)
                .GroupBy(v => v.TimeStamp.Hour)
                .Select(g => new VotingTrendData
                {
                    Hour = g.Key,
                    VoteCount = g.Count()
                })
                .OrderBy(vt => vt.Hour)
                .ToListAsync();

            return new ElectionResultViewModel
            {
                ElectionID = election.ElectionID,
                ElectionTitle = election.Title,
                ElectionDescription = election.Description,
                StartDateTime = election.StartDateTime,
                EndDateTime = election.EndDateTime,
                TotalRegisteredStudents = totalStudents,
                TotalVotesCast = totalVotes,
                TurnoutPercentage = Math.Round(turnoutPercentage, 2),
                CandidateResults = candidateResults,
                VotingTrend = votingTrend
            };
        }

        public async Task<List<VoterParticipation>> GetVoterParticipationAsync(int electionId)
        {
            var students = await _context.Students
                .Where(s => s.IsActive)
                .Select(s => new VoterParticipation
                {
                    StudentNumber = s.StudentNumber,
                    FullName = s.FullName,
                    Email = s.Email,
                    ParticipationStatus = s.Votes.Any(v => v.ElectionID == electionId) ? "Voted" : "Not Voted",
                    VotedAt = s.Votes
                        .Where(v => v.ElectionID == electionId)
                        .Select(v => (DateTime?)v.TimeStamp)
                        .FirstOrDefault()
                })
                .OrderBy(vp => vp.FullName)
                .ToListAsync();

            return students;
        }

        public async Task<byte[]> ExportResultsToCsvAsync(int electionId)
        {
            var results = await GetElectionResultsAsync(electionId);
            var participation = await GetVoterParticipationAsync(electionId);

            var csv = new StringBuilder();
            
            // Election information
            csv.AppendLine($"Election Results: {results.ElectionTitle}");
            csv.AppendLine($"Period: {results.StartDateTime:yyyy-MM-dd HH:mm} to {results.EndDateTime:yyyy-MM-dd HH:mm}");
            csv.AppendLine($"Total Students: {results.TotalRegisteredStudents}");
            csv.AppendLine($"Total Votes: {results.TotalVotesCast}");
            csv.AppendLine($"Turnout: {results.TurnoutPercentage}%");
            csv.AppendLine();

            // Candidate results
            csv.AppendLine("Candidate Results");
            csv.AppendLine("Candidate Name,Position,Votes Received,Vote Percentage");
            foreach (var candidate in results.CandidateResults)
            {
                csv.AppendLine($"\"{candidate.CandidateName}\",\"{candidate.Position}\",{candidate.VotesReceived},{candidate.VotePercentage:F2}%");
            }
            csv.AppendLine();

            // Voter participation (without revealing vote choices)
            csv.AppendLine("Voter Participation");
            csv.AppendLine("Student Number,Full Name,Email,Status,Voted At");
            foreach (var voter in participation)
            {
                var votedAtStr = voter.VotedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                csv.AppendLine($"\"{voter.StudentNumber}\",\"{voter.FullName}\",\"{voter.Email}\",\"{voter.ParticipationStatus}\",\"{votedAtStr}\"");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }
    }
}






