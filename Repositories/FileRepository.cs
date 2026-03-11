using File_Upload_API.Data;
using File_Upload_API.Models;

namespace File_Upload_API.Repositories
{
    public class FileRepository: IFileRepository
    {
        private readonly AppDbContext _context;
        public FileRepository(AppDbContext context) { 
        _context = context;
        }
        public async Task<FileRecord> AddAsync(FileRecord file)
        {
            _context.Files.Add(file);
            await _context.SaveChangesAsync();
            return file;
        }
        public async Task<FileRecord> GetAsync(int id)
        {
            return await _context.Files.FindAsync(id);
        }
    }
}
