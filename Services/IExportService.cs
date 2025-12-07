namespace EVotingSystem.Services
{
    public interface IExportService
    {
        Task<byte[]> ExportElectionResultsToCsvAsync(int electionId);
        Task<byte[]> ExportTurnoutReportToCsvAsync(int electionId);
        Task<byte[]> ExportParticipationListToCsvAsync(int electionId);
        Task<byte[]> ExportDepartmentAnalyticsToCsvAsync(int electionId);
    }
}






