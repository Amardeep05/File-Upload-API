using File_Upload_API.Models;
using File_Upload_API.Repositories;

namespace File_Upload_API.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IFileRepository _repo;
        private readonly ILogger<FileService> _logger;

        public FileService(IWebHostEnvironment env, IFileRepository repo,
                       ILogger<FileService> logger)
        {
            _env = env;
            _repo = repo;
            _logger = logger;
        }
        public async Task<FileRecord> UploadFileAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    throw new Exception("File is empty");
                var allowedExtensions = new[] { ".jpg", ".png", ".pdf" };
                var extension = Path.GetExtension(file.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                    throw new Exception("Invalid file type");
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid() + extension;
                var path = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                var record = new FileRecord
                {
                    FileName = file.FileName,
                    FilePath = path,
                    ContentType = file.ContentType,
                    UploadedOn = DateTime.UtcNow
                };
                await _repo.AddAsync(record);
                return record;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "File upload failed");
                throw;
            }
        }

        public async Task<(byte[], string, string)> DownloadFileAsync(int id)
        {
            var file = await _repo.GetAsync(id);
            if (file == null)
                throw new Exception("File not found");
            var bytes = await File.ReadAllBytesAsync(file.FilePath);
            return (bytes, file.ContentType, file.FileName);
        }
    }
}
