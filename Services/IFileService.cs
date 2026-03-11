using File_Upload_API.Models;

namespace File_Upload_API.Services
{
    public interface IFileService
    {
        Task<FileRecord> UploadFileAsync(IFormFile file);
        Task<(byte[], string, string)> DownloadFileAsync(int id);
    }
}
