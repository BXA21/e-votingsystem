using Microsoft.AspNetCore.Http;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Interface for file upload operations
    /// </summary>
    public interface IFileUploadService
    {
        Task<(bool Success, string? FilePath, string Message)> UploadCandidatePhotoAsync(IFormFile file);
        bool DeleteFile(string filePath);
        bool IsValidImageFile(IFormFile file);
    }
}






