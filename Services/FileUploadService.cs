using Microsoft.AspNetCore.Http;

namespace EVotingSystem.Services
{
    /// <summary>
    /// Implementation of file upload operations
    /// </summary>
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
        private readonly long _maxFileSizeBytes;

        public FileUploadService(IWebHostEnvironment environment, IConfiguration configuration)
        {
            _environment = environment;
            _configuration = configuration;
            
            // Get max file size from config (default 2MB)
            var maxSizeMB = _configuration.GetValue<int>("AppSettings:MaxFileUploadSizeMB", 2);
            _maxFileSizeBytes = maxSizeMB * 1024 * 1024;
        }

        public bool IsValidImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            // Check file size
            if (file.Length > _maxFileSizeBytes)
                return false;

            // Check extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                return false;

            return true;
        }

        public async Task<(bool Success, string? FilePath, string Message)> UploadCandidatePhotoAsync(IFormFile file)
        {
            if (!IsValidImageFile(file))
            {
                var maxSizeMB = _maxFileSizeBytes / (1024 * 1024);
                return (false, null, $"Invalid file. Please upload an image file ({string.Join(", ", _allowedExtensions)}) less than {maxSizeMB}MB.");
            }

            try
            {
                // Create uploads directory if it doesn't exist
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate unique filename
                var fileExtension = Path.GetExtension(file.FileName);
                var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Save file
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // Return relative path for database storage
                var relativePath = $"/uploads/{uniqueFileName}";
                return (true, relativePath, "File uploaded successfully.");
            }
            catch (Exception ex)
            {
                return (false, null, $"File upload failed: {ex.Message}");
            }
        }

        public bool DeleteFile(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                    return false;

                // Convert relative path to absolute path
                var absolutePath = Path.Combine(_environment.WebRootPath, filePath.TrimStart('/'));
                
                if (File.Exists(absolutePath))
                {
                    File.Delete(absolutePath);
                    return true;
                }
                
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}






