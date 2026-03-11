using File_Upload_API.Models;

namespace File_Upload_API.Repositories
{
    public interface IFileRepository
    {
        Task<FileRecord> AddAsync(FileRecord file);
        Task<FileRecord> GetAsync(int id);
    }
}
