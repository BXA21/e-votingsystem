using EVotingSystem.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace EVotingSystem.Services
{
    public class ExportService : IExportService
    {
        private readonly ApplicationDbContext _context;

        public ExportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<byte[]> ExportElectionResultsToCsvAsync(int electionId)
        {
            var election = await _context.Elections
                .Include(e => e.Candidates)
                .ThenInclude(c => c.Votes)
                .FirstOrDefaultAsync(e => e.ElectionID == electionId);

            if (election == null) return Array.Empty<byte>();

            var sb = new StringBuilder();
            sb.AppendLine("Election Results Report");
            sb.AppendLine($"Election: {election.Title}");
            sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine("Candidate Name,Position,Total Votes,Percentage");

            var totalVotes = election.Votes.Count;
            foreach (var candidate in election.Candidates.OrderByDescending(c => c.Votes.Count))
            {
                var votes = candidate.Votes.Count;
                var percentage = totalVotes > 0 ? (votes * 100.0 / totalVotes) : 0;
                sb.AppendLine($"\"{candidate.FullName}\",\"{candidate.Position}\",{votes},{percentage:F2}%");
            }

            sb.AppendLine();
            sb.AppendLine($"Total Votes Cast: {totalVotes}");

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<byte[]> ExportTurnoutReportToCsvAsync(int electionId)
        {
            var election = await _context.Elections
                .Include(e => e.Votes)
                .FirstOrDefaultAsync(e => e.ElectionID == electionId);

            if (election == null) return Array.Empty<byte>();

            var totalStudents = await _context.Students.CountAsync(s => s.IsActive);
            var votedCount = election.Votes.Select(v => v.StudentID).Distinct().Count();
            var turnout = totalStudents > 0 ? (votedCount * 100.0 / totalStudents) : 0;

            var sb = new StringBuilder();
            sb.AppendLine("Voter Turnout Report");
            sb.AppendLine($"Election: {election.Title}");
            sb.AppendLine($"Period: {election.StartDateTime:yyyy-MM-dd} to {election.EndDateTime:yyyy-MM-dd}");
            sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine("Metric,Value");
            sb.AppendLine($"Total Registered Students,{totalStudents}");
            sb.AppendLine($"Total Votes Cast,{votedCount}");
            sb.AppendLine($"Turnout Percentage,{turnout:F2}%");
            sb.AppendLine($"Not Voted,{totalStudents - votedCount}");

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<byte[]> ExportParticipationListToCsvAsync(int electionId)
        {
            var votes = await _context.Votes
                .Include(v => v.Student)
                .Where(v => v.ElectionID == electionId)
                .OrderBy(v => v.TimeStamp)
                .ToListAsync();

            var election = await _context.Elections.FindAsync(electionId);

            var sb = new StringBuilder();
            sb.AppendLine("Voter Participation List");
            sb.AppendLine($"Election: {election?.Title}");
            sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine("Student Number,Full Name,Voted Date,Voted Time,Device Type");

            foreach (var vote in votes)
            {
                sb.AppendLine($"\"{vote.Student?.StudentNumber}\",\"{vote.Student?.FullName}\",{vote.TimeStamp:yyyy-MM-dd},{vote.TimeStamp:HH:mm:ss},{vote.DeviceType ?? "Unknown"}");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<byte[]> ExportDepartmentAnalyticsToCsvAsync(int electionId)
        {
            var election = await _context.Elections.FindAsync(electionId);
            var students = await _context.Students.Where(s => s.IsActive).ToListAsync();
            var votes = await _context.Votes
                .Include(v => v.Student)
                .Where(v => v.ElectionID == electionId)
                .ToListAsync();

            var departmentStats = students
                .GroupBy(s => s.Department ?? "Not Specified")
                .Select(g => new
                {
                    Department = g.Key,
                    TotalStudents = g.Count(),
                    VotedCount = votes.Count(v => v.Student != null && (v.Student.Department ?? "Not Specified") == g.Key),
                    Turnout = g.Count() > 0 ? (votes.Count(v => v.Student != null && (v.Student.Department ?? "Not Specified") == g.Key) * 100.0 / g.Count()) : 0
                })
                .OrderByDescending(x => x.Turnout)
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine("Department-wise Turnout Analysis");
            sb.AppendLine($"Election: {election?.Title}");
            sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine("Department,Total Students,Voted,Turnout %");

            foreach (var stat in departmentStats)
            {
                sb.AppendLine($"\"{stat.Department}\",{stat.TotalStudents},{stat.VotedCount},{stat.Turnout:F2}%");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }
    }
}






